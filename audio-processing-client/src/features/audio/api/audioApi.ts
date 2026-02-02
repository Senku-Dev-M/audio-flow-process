import type { AudioDetails, AudioListItem, AudioListQuery, UploadAudioRequest, UploadAudioResponse } from '../types';

const RAW_BASE_URL = import.meta.env.VITE_API_BASE_URL;
const DEFAULT_BASE_URL =
  typeof RAW_BASE_URL === 'string' && RAW_BASE_URL.trim().length > 0
    ? RAW_BASE_URL.trim()
    : '/api';

const normalizeBaseUrl = (baseUrl: string) => baseUrl.replace(/\/+$/, '');

const buildUrl = (path: string) => {
  const normalized = normalizeBaseUrl(DEFAULT_BASE_URL);
  if (path.startsWith('/')) {
    return `${normalized}${path}`;
  }
  return `${normalized}/${path}`;
};

const tryParseJson = (payload: string): unknown => {
  try {
    return JSON.parse(payload) as unknown;
  } catch {
    return null;
  }
};

const extractErrorMessage = (data: unknown): string | null => {
  if (!data) return null;
  if (typeof data === 'string') return data;
  if (typeof data === 'object' && 'message' in data) {
    const message = (data as { message?: unknown }).message;
    return typeof message === 'string' ? message : null;
  }
  return null;
};

const handleResponse = async <T>(response: Response): Promise<T> => {
  if (response.ok) {
    return (await response.json()) as T;
  }

  const text = await response.text();
  const parsed = tryParseJson(text);
  const message = extractErrorMessage(parsed) ?? text ?? 'Request failed.';
  throw new Error(message.trim() || 'Request failed.');
};

export const uploadAudio = async (
  request: UploadAudioRequest,
  signal?: AbortSignal,
): Promise<UploadAudioResponse> => {
  const formData = new FormData();
  formData.append('file', request.file);
  formData.append('userId', request.userId);

  const response = await fetch(buildUrl('/audio/upload'), {
    method: 'POST',
    body: formData,
    signal,
  });

  return handleResponse<UploadAudioResponse>(response);
};

export const fetchAudiosByUser = async (
  query: AudioListQuery,
  signal?: AbortSignal,
): Promise<AudioListItem[]> => {
  const params = new URLSearchParams({ userId: query.userId });
  const response = await fetch(`${buildUrl('/audio')}?${params.toString()}`, {
    method: 'GET',
    signal,
  });

  return handleResponse<AudioListItem[]>(response);
};

export const fetchAudioById = async (id: string, signal?: AbortSignal): Promise<AudioDetails> => {
  const safeId = encodeURIComponent(id);
  const response = await fetch(buildUrl(`/audio/${safeId}`), {
    method: 'GET',
    signal,
  });

  return handleResponse<AudioDetails>(response);
};
