export interface AudioListItem {
  id: string;
  userId: string | null;
  originalFileName: string;
  mimeType: string;
  fileSize: number;
  fileUrl: string;
  uploadedAt: string;
  summary: string;
  language: string | null;
}

export interface AudioDetails {
  id: string;
  userId: string | null;
  originalFileName: string;
  mimeType: string;
  fileSize: number;
  fileUrl: string;
  uploadedAt: string;
  summary: string;
  transcription: string;
  language: string | null;
}

export interface AudioMetadata {
  id: string;
  name: string;
  url: string;
  type: string;
  size: number;
  uploadedAt: string;
  language: string | null;
}

export interface ProcessingResult {
  summary: string;
  transcription: string;
  language: string | null;
}

export interface UploadAudioResponse {
  id: string;
  fileUrl: string;
  uploadedAt: string;
}

export interface UploadAudioRequest {
  file: File;
  userId: string;
}

export interface AudioListQuery {
  userId: string;
}
