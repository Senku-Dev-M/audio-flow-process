namespace audio_processing_service.Infrastructure.AudioProcessing.Compression;

using System.ComponentModel;
using System.Diagnostics;
using audio_processing_service.Application.Ports.Out;
using Microsoft.Extensions.Logging;

public sealed class FfmpegAudioCompressor : IAudioCompressor
{
    private readonly FfmpegOptions _options;
    private readonly ILogger<FfmpegAudioCompressor> _logger;

    public FfmpegAudioCompressor(FfmpegOptions options, ILogger<FfmpegAudioCompressor> logger)
    {
        _options = options;
        _logger = logger;
    }

    public async Task<CompressedAudio> CompressToAacAsync(Stream content, CancellationToken cancellationToken = default)
    {
        if (content is null)
        {
            throw new ArgumentNullException(nameof(content));
        }

        var inputSize = content.CanSeek ? content.Length : (long?)null;

        if (content.CanSeek)
        {
            content.Position = 0;
        }

        var inputPath = TryGetExistingFilePath(content);
        var ownsInputFile = inputPath is null;
        inputPath ??= CreateTempFilePath("audio-input", ".tmp");
        var outputPath = CreateTempFilePath("audio-output", ".aac");
        var outputStreamCreated = false;

        try
        {
            if (ownsInputFile)
            {
                await using (var inputFile = new FileStream(
                    inputPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    FileOptions.Asynchronous))
                {
                    await content.CopyToAsync(inputFile, cancellationToken);
                }
            }

            var startTime = DateTimeOffset.UtcNow;
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "Starting AAC compression at {StartTimeUtc}. InputSizeBytes: {InputSizeBytes}",
                startTime,
                inputSize);

            using var process = StartFfmpegProcess(inputPath, outputPath);

            var errorTask = process.StandardError.ReadToEndAsync();
            try
            {
                await process.WaitForExitAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                TryKillProcess(process);
                throw;
            }
            var errorOutput = await errorTask;

            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    $"FFmpeg compression failed with exit code {process.ExitCode}. {errorOutput}");
            }

            var outputInfo = GetValidatedOutputFile(outputPath);

            var outputStream = new FileStream(
                outputPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous | FileOptions.DeleteOnClose);

            outputStreamCreated = true;
            stopwatch.Stop();

            var endTime = DateTimeOffset.UtcNow;
            _logger.LogInformation(
                "Finished AAC compression at {EndTimeUtc}. DurationMs: {DurationMs}. OutputSizeBytes: {OutputSizeBytes}",
                endTime,
                stopwatch.ElapsedMilliseconds,
                outputInfo.Length);

            return new CompressedAudio(outputStream, "audio/aac", outputInfo.Length);
        }
        finally
        {
            if (ownsInputFile)
            {
                DeleteTemporaryInputFile(inputPath);
            }

            if (!outputStreamCreated)
            {
                DeleteTemporaryOutputFile(outputPath);
            }
        }
    }

    private Process StartFfmpegProcess(string inputPath, string outputPath)
    {
        var startInfo = CreateFfmpegStartInfo(inputPath, outputPath);
        var process = new Process { StartInfo = startInfo };

        try
        {
            if (!process.Start())
            {
                throw new InvalidOperationException("Failed to start FFmpeg process.");
            }
        }
        catch (Win32Exception ex)
        {
            process.Dispose();
            throw new InvalidOperationException(
                "FFmpeg executable not found. Configure Ffmpeg:Path or ensure ffmpeg is available in PATH.",
                ex);
        }
        catch
        {
            process.Dispose();
            throw;
        }

        return process;
    }

    private ProcessStartInfo CreateFfmpegStartInfo(string inputPath, string outputPath)
    {
        return new ProcessStartInfo
        {
            FileName = _options.BinaryPath,
            Arguments = BuildFfmpegArguments(inputPath, outputPath),
            RedirectStandardError = true,
            RedirectStandardOutput = false,
            UseShellExecute = false,
            CreateNoWindow = true
        };
    }

    private static string BuildFfmpegArguments(string inputPath, string outputPath)
    {
        return $"-y -hide_banner -loglevel error -i \"{inputPath}\" -vn -c:a aac \"{outputPath}\"";
    }

    private static FileInfo GetValidatedOutputFile(string outputPath)
    {
        var outputInfo = new FileInfo(outputPath);
        if (!outputInfo.Exists || outputInfo.Length == 0)
        {
            throw new InvalidOperationException("FFmpeg did not produce a valid output file.");
        }

        return outputInfo;
    }

    private static string CreateTempFilePath(string prefix, string extension)
    {
        return Path.Combine(Path.GetTempPath(), $"{prefix}-{Guid.NewGuid():N}{extension}");
    }

    private static string? TryGetExistingFilePath(Stream content)
    {
        if (content is FileStream fileStream && fileStream.CanSeek && File.Exists(fileStream.Name))
        {
            if (fileStream.Position != 0)
            {
                fileStream.Position = 0;
            }

            return fileStream.Name;
        }

        return null;
    }

    private void DeleteTemporaryInputFile(string inputPath)
    {
        DeleteTemporaryFile(inputPath, "input");
    }

    private void DeleteTemporaryOutputFile(string outputPath)
    {
        DeleteTemporaryFile(outputPath, "output");
    }

    private void DeleteTemporaryFile(string path, string fileKind)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete temporary {FileKind} file at {Path}", fileKind, path);
        }
    }

    private void TryKillProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(true);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to terminate FFmpeg process.");
        }
    }
}
