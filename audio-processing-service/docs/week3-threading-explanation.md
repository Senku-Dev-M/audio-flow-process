# Week 3 - Threading and Audio Summary
## Audio summary (<= 50 characters)
The summary is built from the transcription:
1. Normalize spaces and line breaks.
2. Try to use the first sentence (if present).
3. If it still exceeds the limit, truncate to 50 characters.

This guarantees the final text does not exceed the limit.

## AI model (lightweight for the server)
Groq API with `whisper-large-v3` is used. The heavy inference runs outside the server, so the service only performs an HTTP call and does not need to download or run local models. This keeps the server light on CPU/RAM and simplifies deployment.

Language is sent as a 2-letter ISO code (for example `en`, `es`, `pt`). If not provided, `en` is used by default.

## Extraction time logs
A `Stopwatch` is added and logs include start time, end time, and duration in milliseconds during transcription/summary extraction. This allows measuring the real cost in production.

## Threading and total time improvement
FFmpeg compression and transcription/summary extraction run in parallel with `Task.WhenAll`.

Benefit:
- Sequentially, total time is: `T_total = T_compression + T_transcription`.
- In parallel, total time is approximately: `T_total = max(T_compression, T_transcription)`.

Because both tasks are independent and use different resources (FFmpeg as an external process and transcription via network/remote CPU), concurrency reduces overall wait time and improves throughput.

## Persistence and API
Full transcription, summary, and language are stored in the database. The `GET /api/audio/{id}` endpoint exposes these fields for later queries.
