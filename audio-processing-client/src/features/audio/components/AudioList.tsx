import { Clock, ExternalLink, FileText, Headphones, RefreshCw } from 'lucide-react';
import { useEffect, useMemo, useState } from 'react';
import type { KeyboardEvent } from 'react';

import { fetchAudioById } from '../api/audioApi';
import type { AudioDetails, AudioListItem } from '../types';

interface AudioListProps {
  audios: AudioListItem[];
  isLoading: boolean;
  error: string | null;
  onRefresh: () => void;
  showHeader?: boolean;
  pageSize?: number;
}

const formatFileSize = (size: number) => {
  if (size <= 0) return '0 B';
  const units = ['B', 'KB', 'MB', 'GB'];
  const index = Math.min(Math.floor(Math.log(size) / Math.log(1024)), units.length - 1);
  const value = size / Math.pow(1024, index);
  return `${value.toFixed(2)} ${units[index]}`;
};

const formatDate = (iso: string) => {
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) {
    return 'Date unavailable';
  }
  return date.toLocaleString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
};

const formatLanguage = (value?: string | null) => (value ? value.toUpperCase() : 'N/A');

export const AudioList = ({
  audios,
  isLoading,
  error,
  onRefresh,
  showHeader = true,
  pageSize = 5,
}: AudioListProps) => {
  const [expandedId, setExpandedId] = useState<string | null>(null);
  const [detailsById, setDetailsById] = useState<Record<string, AudioDetails>>({});
  const [detailsLoadingId, setDetailsLoadingId] = useState<string | null>(null);
  const [detailsError, setDetailsError] = useState<Record<string, string>>({});
  const [currentPage, setCurrentPage] = useState(1);

  const totalPages = Math.max(1, Math.ceil(audios.length / pageSize));
  const pagedAudios = useMemo(() => {
    const start = (currentPage - 1) * pageSize;
    return audios.slice(start, start + pageSize);
  }, [audios, currentPage, pageSize]);

  useEffect(() => {
    if (currentPage > totalPages) {
      setCurrentPage(totalPages);
      return;
    }

    if (currentPage < 1) {
      setCurrentPage(1);
    }
  }, [currentPage, totalPages]);

  useEffect(() => {
    if (!expandedId) return;
    if (!pagedAudios.some(audio => audio.id === expandedId)) {
      setExpandedId(null);
    }
  }, [expandedId, pagedAudios]);

  const toggleDetails = async (id: string) => {
    if (expandedId === id) {
      setExpandedId(null);
      return;
    }

    setExpandedId(id);

    if (detailsById[id] || detailsLoadingId === id) {
      return;
    }

    setDetailsLoadingId(id);
    setDetailsError(prev => ({ ...prev, [id]: '' }));

    try {
      const details = await fetchAudioById(id);
      setDetailsById(prev => ({ ...prev, [id]: details }));
    } catch (fetchError) {
      const message = fetchError instanceof Error ? fetchError.message : 'Unable to load details.';
      setDetailsError(prev => ({ ...prev, [id]: message }));
    } finally {
      setDetailsLoadingId(prev => (prev === id ? null : prev));
    }
  };

  const handleKeyToggle = (event: KeyboardEvent<HTMLElement>, id: string) => {
    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault();
      void toggleDetails(id);
    }
  };

  return (
    <section className="card list-card">
      {showHeader && (
        <header className="card-header">
          <div>
            <p className="eyebrow">Your audio</p>
            <h2>Upload history</h2>
            <p className="subtitle">Find your latest processed files.</p>
          </div>
          <button type="button" className="ghost-button" onClick={onRefresh} disabled={isLoading}>
            <RefreshCw size={16} />
            Refresh
          </button>
        </header>
      )}

      {isLoading && <p className="hint">Loading list...</p>}
      {error && <p className="alert error">{error}</p>}

      {!isLoading && audios.length === 0 && !error && (
        <div className="empty-state">
          <Headphones size={28} />
          <p>No audio files found for this user.</p>
        </div>
      )}

      <div className="audio-grid">
        {pagedAudios.map((audio) => (
          <article
            key={audio.id}
            className={`audio-card ${expandedId === audio.id ? 'is-open' : ''}`}
            role="button"
            tabIndex={0}
            onClick={() => void toggleDetails(audio.id)}
            onKeyDown={event => handleKeyToggle(event, audio.id)}
          >
            <div className="audio-card-header">
              <div>
                <p className="audio-title">{audio.originalFileName}</p>
                <p className="audio-meta">
                  {audio.mimeType} - {formatFileSize(audio.fileSize)}
                </p>
              </div>
              <span className="badge">{formatLanguage(audio.language)}</span>
            </div>

            <p className="audio-summary">
              <FileText size={14} />
              {audio.summary}
            </p>

            <div className="audio-footer">
              <span className="audio-date">
                <Clock size={14} />
                {formatDate(audio.uploadedAt)}
              </span>
              <a
                className="link-button"
                href={audio.fileUrl}
                target="_blank"
                rel="noreferrer"
                onClick={event => event.stopPropagation()}
              >
                Listen
                <ExternalLink size={14} />
              </a>
            </div>

            {expandedId === audio.id && (
              <div className="audio-details">
                {detailsLoadingId === audio.id && <p className="hint">Loading details...</p>}
                {detailsError[audio.id] && <p className="alert error">{detailsError[audio.id]}</p>}
                {detailsById[audio.id] && (
                  <>
                    <div className="detail-grid">
                      <div>
                        <span>Language</span>
                        <strong>{formatLanguage(detailsById[audio.id].language)}</strong>
                      </div>
                      <div>
                        <span>Uploaded</span>
                        <strong>{formatDate(detailsById[audio.id].uploadedAt)}</strong>
                      </div>
                      <div>
                        <span>Size</span>
                        <strong>{formatFileSize(detailsById[audio.id].fileSize)}</strong>
                      </div>
                      <div>
                        <span>Type</span>
                        <strong>{detailsById[audio.id].mimeType}</strong>
                      </div>
                    </div>
                    <div className="detail-panel">
                      <h4>Transcript</h4>
                      <p>{detailsById[audio.id].transcription || 'No transcript available.'}</p>
                    </div>
                  </>
                )}
              </div>
            )}
          </article>
        ))}
      </div>

      {audios.length > pageSize && (
        <div className="pagination">
          <div className="pagination-info">
            Page {currentPage} of {totalPages}
          </div>
          <div className="pagination-controls">
            <button
              type="button"
              className="ghost-button"
              onClick={() => setCurrentPage(prev => Math.max(1, prev - 1))}
              disabled={currentPage === 1 || isLoading}
            >
              Previous
            </button>
            <button
              type="button"
              className="ghost-button"
              onClick={() => setCurrentPage(prev => Math.min(totalPages, prev + 1))}
              disabled={currentPage === totalPages || isLoading}
            >
              Next
            </button>
          </div>
        </div>
      )}
    </section>
  );
};
