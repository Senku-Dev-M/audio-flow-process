create table if not exists audio_files (
  id uuid primary key,
  user_id text,
  original_filename text not null,
  stored_filename text not null,
  mime_type text not null,
  file_size bigint not null,
  file_url text not null,
  uploaded_at timestamptz not null default now()
);
