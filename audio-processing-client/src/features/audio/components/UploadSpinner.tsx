import { Loader2, Zap } from 'lucide-react';

interface UploadSpinnerProps {
  fileName?: string;
}

export const UploadSpinner = ({ fileName }: UploadSpinnerProps) => {
  return (
    <section className="card spinner-card">
      <div className="spinner-orb">
        <Loader2 className="spinner-icon" size={28} />
        <span className="spinner-core">
          <Zap size={16} />
        </span>
      </div>
      <h3>Processing audio</h3>
      <p className="subtitle">{fileName || 'Preparing your file...'}</p>
      <div className="progress-track">
        <div className="progress-fill">
          <span className="progress-sheen" />
        </div>
      </div>
      <div className="progress-steps">
        <span>Uploading...</span>
        <span>Analyzing...</span>
        <span>Finalizing...</span>
      </div>
    </section>
  );
};
