import { AudioList, useAudioUpload } from '../features/audio';
import { useUser } from '../shared/context/UserContext';

export const HistoryPage = () => {
  const { userId } = useUser();
  const { audios, isFetching, listError, refreshList } = useAudioUpload(userId);

  return (
    <section className="page-section">
      <div className="section-header split">
        <div>
          <p className="eyebrow">History</p>
          <h2>Recent uploads</h2>
          <p className="subtitle">Explore your uploads and listen back whenever you need.</p>
        </div>
        <button className="ghost-button" type="button" onClick={refreshList} disabled={isFetching}>
          Refresh
        </button>
      </div>

      <AudioList
        audios={audios}
        isLoading={isFetching}
        error={listError}
        onRefresh={refreshList}
        showHeader={false}
        pageSize={5}
      />
    </section>
  );
};
