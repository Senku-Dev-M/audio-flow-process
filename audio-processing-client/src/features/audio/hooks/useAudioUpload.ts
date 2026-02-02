import { useCallback, useEffect, useRef, useState } from 'react';

import { fetchAudioById, fetchAudiosByUser, uploadAudio } from '../api/audioApi';
import type { AudioDetails, AudioListItem } from '../types';

const MAX_FILE_SIZE_MB = 20;
const MAX_FILE_SIZE_BYTES = MAX_FILE_SIZE_MB * 1024 * 1024;

const toErrorMessage = (error: unknown): string => {
  if (error instanceof Error) {
    return error.message;
  }
  return 'Unexpected error. Please try again.';
};

export interface UseAudioUploadState {
  selectedFile: File | null;
  audios: AudioListItem[];
  activeAudio: AudioDetails | null;
  isUploading: boolean;
  isFetching: boolean;
  uploadError: string | null;
  listError: string | null;
  uploadSuccess: string | null;
  selectFile: (file: File) => void;
  clearSelection: () => void;
  clearActiveAudio: () => void;
  upload: () => Promise<void>;
  refreshList: () => Promise<void>;
}

export const useAudioUpload = (userId: string): UseAudioUploadState => {
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [audios, setAudios] = useState<AudioListItem[]>([]);
  const [activeAudio, setActiveAudio] = useState<AudioDetails | null>(null);
  const [isUploading, setIsUploading] = useState(false);
  const [isFetching, setIsFetching] = useState(false);
  const [uploadError, setUploadError] = useState<string | null>(null);
  const [listError, setListError] = useState<string | null>(null);
  const [uploadSuccess, setUploadSuccess] = useState<string | null>(null);

  const listAbortRef = useRef<AbortController | null>(null);
  const uploadAbortRef = useRef<AbortController | null>(null);

  const refreshList = useCallback(async () => {
    const trimmedUserId = userId.trim();
    if (!trimmedUserId) {
      setAudios([]);
      setListError(null);
      return;
    }

    listAbortRef.current?.abort();
    const controller = new AbortController();
    listAbortRef.current = controller;

    setIsFetching(true);
    setListError(null);

    try {
      const result = await fetchAudiosByUser({ userId: trimmedUserId }, controller.signal);
      setAudios(result);
    } catch (error) {
      if (error instanceof DOMException && error.name === 'AbortError') {
        return;
      }
      setListError(toErrorMessage(error));
    } finally {
      setIsFetching(false);
    }
  }, [userId]);

  useEffect(() => {
    void refreshList();

    return () => {
      listAbortRef.current?.abort();
      uploadAbortRef.current?.abort();
    };
  }, [refreshList]);

  useEffect(() => {
    setSelectedFile(null);
    setUploadError(null);
    setUploadSuccess(null);
    setActiveAudio(null);
  }, [userId]);

  const selectFile = useCallback((file: File) => {
    if (!file.type.startsWith('audio/')) {
      setUploadError('Only audio files are allowed.');
      return;
    }

    if (file.size > MAX_FILE_SIZE_BYTES) {
      setUploadError(`File exceeds the ${MAX_FILE_SIZE_MB}MB limit.`);
      return;
    }

    setSelectedFile(file);
    setUploadError(null);
    setUploadSuccess(null);
  }, []);

  const clearSelection = useCallback(() => {
    setSelectedFile(null);
    setUploadError(null);
  }, []);

  const clearActiveAudio = useCallback(() => {
    setActiveAudio(null);
    setUploadSuccess(null);
  }, []);

  const upload = useCallback(async () => {
    const trimmedUserId = userId.trim();
    if (!trimmedUserId) {
      setUploadError('Enter a User ID to continue.');
      return;
    }

    if (!selectedFile) {
      setUploadError('Select an audio file.');
      return;
    }

    setIsUploading(true);
    setUploadError(null);
    setUploadSuccess(null);

    uploadAbortRef.current?.abort();
    const controller = new AbortController();
    uploadAbortRef.current = controller;

    let uploadSucceeded = false;

    try {
      const uploadResult = await uploadAudio({ file: selectedFile, userId: trimmedUserId }, controller.signal);
      uploadSucceeded = true;
      const details = await fetchAudioById(uploadResult.id, controller.signal);
      setActiveAudio(details);
      setUploadSuccess('Audio uploaded and processed. Here are the results.');
      setSelectedFile(null);
    } catch (error) {
      if (error instanceof DOMException && error.name === 'AbortError') {
        return;
      }
      setUploadError(toErrorMessage(error));
    } finally {
      if (uploadSucceeded) {
        await refreshList();
      }
      setIsUploading(false);
    }
  }, [refreshList, selectedFile, userId]);

  return {
    selectedFile,
    audios,
    activeAudio,
    isUploading,
    isFetching,
    uploadError,
    listError,
    uploadSuccess,
    selectFile,
    clearSelection,
    clearActiveAudio,
    upload,
    refreshList,
  };
};
