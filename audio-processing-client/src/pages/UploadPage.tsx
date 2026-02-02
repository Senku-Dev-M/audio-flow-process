import { AudioResults, UploadForm, UploadSpinner, useAudioUpload } from '../features/audio';
import { useUser } from '../shared/context/UserContext';

export const UploadPage = () => {
  const { userId, setUserId } = useUser();
  const {
    selectedFile,
    activeAudio,
    isUploading,
    uploadError,
    uploadSuccess,
    selectFile,
    clearSelection,
    clearActiveAudio,
    upload,
  } = useAudioUpload(userId);

  return (
    <section className="page-section">
      <div className="section-header">
        <p className="eyebrow">Upload</p>
        <h2>Upload and process your audio</h2>
        <p className="subtitle">Select the file, track progress, and review the final result.</p>
      </div>

      <div className="layout">
        {isUploading ? (
          <UploadSpinner fileName={selectedFile?.name} />
        ) : activeAudio ? (
          <AudioResults audio={activeAudio} onReset={clearActiveAudio} />
        ) : (
          <UploadForm
            userId={userId}
            onUserIdChange={setUserId}
            selectedFile={selectedFile}
            isUploading={isUploading}
            uploadError={uploadError}
            uploadSuccess={uploadSuccess}
            onFileSelect={selectFile}
            onClear={clearSelection}
            onUpload={upload}
          />
        )}
      </div>
    </section>
  );
};
