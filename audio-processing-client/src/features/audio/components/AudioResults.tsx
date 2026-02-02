import { useEffect, useMemo, useRef, useState } from 'react';
import type { ChangeEvent } from 'react';
import { BarChart3, CheckCircle2, Clock, Cpu, Download, FileText, Pause, Play } from 'lucide-react';

import type { AudioDetails } from '../types';

interface AudioResultsProps {
  audio: AudioDetails;
  onReset: () => void;
}

const formatDuration = (seconds?: number) => {
  if (!seconds || Number.isNaN(seconds)) return '0:00';
  const mins = Math.floor(seconds / 60);
  const secs = Math.floor(seconds % 60);
  return `${mins}:${secs.toString().padStart(2, '0')}`;
};

const formatFileSize = (bytes: number) => {
  if (bytes <= 0) return '0 B';
  const units = ['B', 'KB', 'MB', 'GB'];
  const index = Math.min(Math.floor(Math.log(bytes) / Math.log(1024)), units.length - 1);
  const value = bytes / Math.pow(1024, index);
  return `${value.toFixed(2)} ${units[index]}`;
};

const formatLanguage = (value?: string | null) => (value ? value.toUpperCase() : 'N/A');

export const AudioResults = ({ audio, onReset }: AudioResultsProps) => {
  const audioRef = useRef<HTMLAudioElement>(null);
  const [isPlaying, setIsPlaying] = useState(false);
  const [currentTime, setCurrentTime] = useState(0);
  const [duration, setDuration] = useState(0);
  const progress = duration > 0 ? currentTime / duration : 0;

  const waveformBars = useMemo(
    () => Array.from({ length: 48 }).map(() => Math.max(20, Math.random() * 100)),
    [],
  );

  useEffect(() => {
    const audioElement = audioRef.current;
    if (!audioElement) return;

    const handleLoaded = () => setDuration(audioElement.duration);
    const handleTime = () => setCurrentTime(audioElement.currentTime);
    const handleEnded = () => {
      setIsPlaying(false);
      setCurrentTime(0);
    };

    audioElement.addEventListener('loadedmetadata', handleLoaded);
    audioElement.addEventListener('timeupdate', handleTime);
    audioElement.addEventListener('ended', handleEnded);

    return () => {
      audioElement.removeEventListener('loadedmetadata', handleLoaded);
      audioElement.removeEventListener('timeupdate', handleTime);
      audioElement.removeEventListener('ended', handleEnded);
    };
  }, [audio.fileUrl]);

  const togglePlay = () => {
    const audioElement = audioRef.current;
    if (!audioElement) return;
    if (isPlaying) {
      audioElement.pause();
    } else {
      audioElement.play();
    }
    setIsPlaying((prev) => !prev);
  };

  const handleSeek = (event: ChangeEvent<HTMLInputElement>) => {
    const time = Number(event.target.value);
    if (!audioRef.current) return;
    audioRef.current.currentTime = time;
    setCurrentTime(time);
  };

  const handleCopy = async () => {
    if (!navigator.clipboard) return;
    try {
      await navigator.clipboard.writeText(audio.transcription);
    } catch {
      // Ignore clipboard failures to avoid blocking UX.
    }
  };

  return (
    <section className="card results-card">
      <header className="results-header">
        <div className="results-title">
          <div className="results-icon">
            <Cpu size={28} />
          </div>
          <div>
            <p className="eyebrow">Results</p>
            <h2>{audio.originalFileName}</h2>
            <p className="subtitle">
              {audio.mimeType} - {formatFileSize(audio.fileSize)}
            </p>
          </div>
        </div>

        <div className="results-actions">
          <button className="ghost-button" type="button" onClick={onReset}>
            Upload another
          </button>
          <a className="primary-button small" href={audio.fileUrl} target="_blank" rel="noreferrer">
            <Download size={16} />
            Download
          </a>
        </div>
      </header>

      <div className="results-status">
        <CheckCircle2 size={18} />
        Audio processed successfully.
      </div>

      <div className="player">
        <audio ref={audioRef} src={audio.fileUrl} preload="metadata" />
        <button className="play-button" type="button" onClick={togglePlay}>
          {isPlaying ? <Pause size={18} /> : <Play size={18} />}
        </button>
        <div className="player-progress">
          <div className="waveform">
            {waveformBars.map((height, index) => {
              const isActive = index / waveformBars.length < progress;
              return (
                <span
                  key={`wave-${index}`}
                  style={{
                    height: `${height}%`,
                    background: isActive ? 'rgba(34, 211, 238, 0.9)' : 'rgba(148, 163, 184, 0.3)',
                    boxShadow: isActive ? '0 0 8px rgba(34, 211, 238, 0.5)' : 'none',
                  }}
                />
              );
            })}
          </div>
          <input
            type="range"
            min={0}
            max={duration || 0}
            value={currentTime}
            onChange={handleSeek}
          />
        </div>
        <span className="time-label">
          {formatDuration(currentTime)} / {formatDuration(duration)}
        </span>
      </div>

      <div className="results-grid">
        <div className="results-panel">
          <div className="panel-header">
            <h3>
              <FileText size={18} />
              Transcript
            </h3>
            <button className="ghost-button small" type="button" onClick={handleCopy}>
              Copy
            </button>
          </div>
          <p className="panel-body">{audio.transcription || 'No transcript available.'}</p>
        </div>

        <div className="results-side">
          <div className="panel">
            <h3>
              <BarChart3 size={18} />
              AI Summary
            </h3>
            <p className="panel-subtitle">Generated from your transcript in the original language.</p>
            <p className="panel-body">{audio.summary || 'No summary available.'}</p>
          </div>

          <div className="panel">
            <h3>
              <Clock size={18} />
              Details
            </h3>
            <div className="detail-row">
              <span>Language</span>
              <span>{formatLanguage(audio.language)}</span>
            </div>
            <div className="detail-row">
              <span>Uploaded</span>
              <span>{new Date(audio.uploadedAt).toLocaleString('en-US')}</span>
            </div>
            <div className="detail-row">
              <span>Size</span>
              <span>{formatFileSize(audio.fileSize)}</span>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
};
