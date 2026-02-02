import { useCallback, useState } from 'react';
import type { ChangeEvent, DragEvent } from 'react';
import { CheckCircle2, FileAudio, Music, UploadCloud, User, X } from 'lucide-react';

interface UploadFormProps {
  userId: string;
  onUserIdChange: (value: string) => void;
  selectedFile: File | null;
  isUploading: boolean;
  uploadError: string | null;
  uploadSuccess: string | null;
  onFileSelect: (file: File) => void;
  onClear: () => void;
  onUpload: () => void;
}

export const UploadForm = ({
  userId,
  onUserIdChange,
  selectedFile,
  isUploading,
  uploadError,
  uploadSuccess,
  onFileSelect,
  onClear,
  onUpload,
}: UploadFormProps) => {
  const [isDragging, setIsDragging] = useState(false);

  const handleDragOver = useCallback((event: DragEvent<HTMLDivElement>) => {
    event.preventDefault();
    setIsDragging(true);
  }, []);

  const handleDragLeave = useCallback((event: DragEvent<HTMLDivElement>) => {
    event.preventDefault();
    setIsDragging(false);
  }, []);

  const handleDrop = useCallback(
    (event: DragEvent<HTMLDivElement>) => {
      event.preventDefault();
      setIsDragging(false);

      if (event.dataTransfer.files && event.dataTransfer.files.length > 0) {
        onFileSelect(event.dataTransfer.files[0]);
      }
    },
    [onFileSelect],
  );

  const handleFileInput = useCallback(
    (event: ChangeEvent<HTMLInputElement>) => {
      if (event.target.files && event.target.files.length > 0) {
        onFileSelect(event.target.files[0]);
      }
    },
    [onFileSelect],
  );

  const isReady = Boolean(selectedFile) && userId.trim().length > 0;

  return (
    <section className="card upload-card">
      <header className="card-header">
        <div>
          <p className="eyebrow">Upload</p>
          <h2>Smart audio processing</h2>
          <p className="subtitle">
            Drag your file or select it from your computer. The system processes it and keeps it ready in your list.
          </p>
        </div>
        <div className="header-chip">
          <span className="pulse-dot" />
          Online
        </div>
      </header>

      <div className="field">
        <label htmlFor="userId">User ID</label>
        <div className="input-shell">
          <User size={16} />
          <input
            id="userId"
            type="text"
            placeholder="demo-user"
            value={userId}
            onChange={(event) => onUserIdChange(event.target.value)}
          />
        </div>
        <p className="hint">Used to fetch your audio history from the backend.</p>
      </div>

      <div className="field">
        <label>Audio language</label>
        <p className="hint">Detected automatically during processing.</p>
      </div>

      <div
        className={`dropzone ${isDragging ? 'dragging' : ''}`}
        onDragOver={handleDragOver}
        onDragLeave={handleDragLeave}
        onDrop={handleDrop}
      >
        <input type="file" accept="audio/*" onChange={handleFileInput} />
        <div className="drop-icon">
          <UploadCloud size={36} />
        </div>
        <h3>Drop your audio here</h3>
        <p>or click to browse your files</p>
        <div className="chip-row">
          <span className="chip">
            <Music size={12} /> MP3
          </span>
          <span className="chip">
            <FileAudio size={12} /> WAV
          </span>
          <span className="chip">Max 20MB</span>
        </div>
      </div>

      {selectedFile && (
        <div className="file-summary">
          <div>
            <p className="file-name">{selectedFile.name}</p>
            <p className="file-meta">
              {(selectedFile.size / (1024 * 1024)).toFixed(2)} MB - {selectedFile.type || 'audio'}
            </p>
          </div>
          <button className="ghost-button" type="button" onClick={onClear}>
            <X size={16} />
            Remove
          </button>
        </div>
      )}

      {uploadError && <p className="alert error">{uploadError}</p>}
      {uploadSuccess && (
        <p className="alert success">
          <CheckCircle2 size={16} />
          {uploadSuccess}
        </p>
      )}

      <button className="primary-button" type="button" onClick={onUpload} disabled={!isReady || isUploading}>
        {isUploading ? 'Uploading...' : 'Upload audio'}
      </button>
    </section>
  );
};
