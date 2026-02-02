import { Link } from 'react-router-dom';
import { FileAudio, Sparkles, Zap } from 'lucide-react';

import Prism from '../shared/components/Prism';

export const HomePage = () => {
  return (
    <section className="home-hero prism-section">
      <div className="prism-bg" aria-hidden="true">
        <Prism
          animationType="rotate"
          timeScale={0.5}
          height={3.5}
          baseWidth={5.5}
          scale={3.6}
          hueShift={0}
          colorFrequency={1}
          noise={0}
          glow={1}
        />
      </div>
      <div className="prism-overlay" aria-hidden="true" />
      <div className="home-hero-text">
        <p className="eyebrow">AudioFlow</p>
        <h1>
          Transcribe your audio. <span>Summarize with AI</span>.
        </h1>
        <p className="subtitle">
          Upload meetings, interviews, or lectures. We transcribe, detect the language, and deliver a concise summary
          in the original language.
        </p>
        <div className="hero-badges">
          <span className="hero-badge">Meetings</span>
          <span className="hero-badge">Interviews</span>
          <span className="hero-badge">Podcasts</span>
          <span className="hero-badge">Classes</span>
        </div>
        <div className="hero-actions">
          <Link className="primary-button small" to="/upload">
            Get started
          </Link>
          <Link className="ghost-button" to="/history">
            View history
          </Link>
        </div>
        <ul className="hero-highlights">
          <li>Automatic language detection</li>
          <li>AI summaries in the original language</li>
          <li>Keep an organized audio history</li>
        </ul>
      </div>

      <div className="upload-preview">
        <div className="preview-dropzone">
          <div className="preview-icon">
            <FileAudio size={28} />
          </div>
          <h3>Upload audio in seconds</h3>
          <p>Drop your file to kick off transcription and AI summarization.</p>
          <div className="preview-chips">
            <span className="preview-chip">MP3</span>
            <span className="preview-chip">WAV</span>
            <span className="preview-chip">AAC</span>
          </div>
        </div>
      </div>

      <div className="home-grid">
        <article className="home-card">
          <div className="home-card-icon">
            <Sparkles size={20} />
          </div>
          <h3>Accurate Transcription</h3>
          <p>Turn speech into text with clarity for meetings and interviews.</p>
        </article>
        <article className="home-card">
          <div className="home-card-icon">
            <Zap size={20} />
          </div>
          <h3>AI Summary</h3>
          <p>We summarize your content with AI in the original language.</p>
        </article>
        <article className="home-card">
          <div className="home-card-icon">
            <FileAudio size={20} />
          </div>
          <h3>Flexible Formats</h3>
          <p>Upload MP3, WAV, AAC, and more without extra steps.</p>
        </article>
      </div>
    </section>
  );
};
