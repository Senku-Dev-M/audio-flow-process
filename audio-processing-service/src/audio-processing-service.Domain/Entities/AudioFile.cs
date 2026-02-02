namespace audio_processing_service.Domain.Entities;

using audio_processing_service.Domain.Exceptions;

public sealed class AudioFile
{
    public Guid Id { get; private set; }
    public string? UserId { get; private set; }
    public string OriginalFilename { get; private set; } = string.Empty;
    public string StoredFilename { get; private set; } = string.Empty;
    public string MimeType { get; private set; } = string.Empty;
    public long FileSize { get; private set; }
    public string FileUrl { get; private set; } = string.Empty;
    public string Transcription { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
    public string? Language { get; private set; }
    public DateTimeOffset UploadedAt { get; private set; }

    private AudioFile()
    {
    }

    public AudioFile(
        Guid id,
        string? userId,
        string originalFilename,
        string storedFilename,
        string mimeType,
        long fileSize,
        string fileUrl,
        string transcription,
        string summary,
        string? language,
        DateTimeOffset uploadedAt)
    {
        if (id == Guid.Empty)
        {
            throw new InvalidAudioException("Audio id cannot be empty.");
        }

        if (userId is not null && string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidAudioException("User id cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(originalFilename))
        {
            throw new InvalidAudioException("Original file name is required.");
        }

        if (string.IsNullOrWhiteSpace(storedFilename))
        {
            throw new InvalidAudioException("Stored file name is required.");
        }

        if (string.IsNullOrWhiteSpace(mimeType))
        {
            throw new InvalidAudioException("Mime type is required.");
        }

        if (fileSize <= 0)
        {
            throw new InvalidAudioException("File size must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(fileUrl))
        {
            throw new InvalidAudioException("File url is required.");
        }

        if (string.IsNullOrWhiteSpace(transcription))
        {
            throw new InvalidAudioException("Transcription is required.");
        }

        if (string.IsNullOrWhiteSpace(summary))
        {
            throw new InvalidAudioException("Summary is required.");
        }

        if (!string.IsNullOrWhiteSpace(language))
        {
            var normalizedLanguage = language.Trim();
            if (normalizedLanguage.Length != 2 || !normalizedLanguage.All(char.IsLetter))
            {
                throw new InvalidAudioException("Language must be a 2-letter ISO code.");
            }
        }

        if (uploadedAt == default)
        {
            throw new InvalidAudioException("Uploaded at is required.");
        }

        Id = id;
        UserId = userId;
        OriginalFilename = originalFilename;
        StoredFilename = storedFilename;
        MimeType = mimeType;
        FileSize = fileSize;
        FileUrl = fileUrl;
        Transcription = transcription;
        Summary = summary;
        Language = string.IsNullOrWhiteSpace(language) ? null : language.Trim();
        UploadedAt = uploadedAt;
    }
}
