# Week 2 Analysis - AAC Compression

## Performance impact
- Compression adds CPU cost and synchronous latency in the same request.
- Temp files add disk I/O and storage usage.
- Bandwidth and persisted size are reduced thanks to AAC.

## Analysis: is it time to introduce threads/background?
Not yet. Compression and upload add ~17-18s in the observed case, but the current flow guarantees the client receives the final URL and correct metadata in a single response. Moving to threads/queues breaks that contract and requires handling intermediate states. Also, using "threads" inside the same API does not remove request blocking or decouple the work; it only parallelizes inside the same process. If background is adopted, the threads run in the worker (separate process), not in the API.

Detailed justification:
- Contract: today the request ends with the final URL; with background there is a pending job and the client must poll or receive a webhook.
- Threads in the API: they do not reduce perceived latency and they increase CPU/memory usage in the same service.
- Complexity: states, status endpoints, retries, and orphan cleanup are required.
- Operations: you need a queue, workers, monitoring, and alerts, plus extra temporary storage.
- UX risk: the client could read a URL that does not exist yet or points to an uncompressed file.
- Cost-benefit: with current volume the operational cost is not justified.

When it does make sense:
- Average latency exceeds an agreed threshold (e.g., 20-25s) or frequent spikes appear.
- File sizes grow and begin to degrade API concurrency.
- You need to scale compression independently.

Recommended next step:
- Keep it synchronous and measure per-stage timings (compression, upload, DB) to decide with data.

## If we decide to use threads/queues: proposed design and flow
Goal: remove compression from the main request without breaking the system. Introduce async processing with states, a queue, and a worker.

### API contract changes
- Upload endpoint responds quickly with a `job_id` and `pending` status.
- Add a `GET /audio/{id}` (or `/jobs/{id}`) endpoint to check status.
- Option: webhooks to notify the client when compression completes.
- The client must handle intermediate states: `pending`, `processing`, `ready`, `failed`.

### New components
- Queue (e.g., RabbitMQ, SQS, Azure Queue): buffer between API and worker.
- Compression worker: separate process that consumes jobs.
- Jobs/metadata table: status, timestamps, errors, retries.
- Staging storage: temporary location for the original file before compression.

### Detailed flow (example)
1) API receives file and validates (size, MIME type).
2) API saves the original file to staging (disk or temp bucket).
3) API creates a DB record with `pending` status.
4) API publishes a message to the queue with `job_id` and file path.
5) API responds to the client with `job_id` and a status URL.
6) Worker consumes the message and marks the job as `processing`.
7) Worker runs ffmpeg, produces AAC, and saves to final storage.
8) Worker updates DB with `ready`, final URL, and sizes.
9) (Optional) Worker triggers a webhook to the client.
10) Cleanup: delete the original file from staging.

### Minimal data structure (example)
- audio_jobs: id, status, created_at, updated_at, attempts, error_message
- audio_files: id, file_url, mime_type, original_filename, stored_filename, file_size
- Optional: `job_id` field in audio_files to link result to the job

### Error handling and retries
- Retries with backoff on compression or upload failures.
- Mark `failed` after N attempts and store the error.
- DLQ (dead-letter queue) for repeatedly failing jobs.
- Manual retry endpoint for failed jobs.

### Consistency and UX
- While the job is `pending/processing`, the client should not assume a final URL.
- Status endpoint returns basic progress and readable error messages.
- Document that the final result is eventual, not immediate.

### Observability
- Metrics per stage: compression time, upload time, file size.
- Logs with a correlation id (`job_id`) to track the full flow.
- Alerts for failure rate and queue backlog.
