namespace audio_processing_service.Adapters.In.WebApi.Controllers;

using audio_processing_service.Adapters.In.WebApi.Models;
using audio_processing_service.Adapters.In.WebApi.Services;
using audio_processing_service.Adapters.In.WebApi.Validation;
using audio_processing_service.Application.Ports.In;
using audio_processing_service.Application.UseCases.GetAudioById;
using audio_processing_service.Application.UseCases.GetAudiosByUser;
using audio_processing_service.Application.UseCases.UploadAudio;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/audio")]
public sealed class AudioController : ControllerBase
{
    private readonly IUploadAudioUseCase _uploadAudioUseCase;
    private readonly IGetAudioByIdUseCase _getAudioByIdUseCase;
    private readonly IGetAudiosByUserUseCase _getAudiosByUserUseCase;
    private readonly IUploadAudioRequestValidator _requestValidator;
    private readonly IUserIdResolver _userIdResolver;

    public AudioController(
        IUploadAudioUseCase uploadAudioUseCase,
        IGetAudioByIdUseCase getAudioByIdUseCase,
        IGetAudiosByUserUseCase getAudiosByUserUseCase,
        IUploadAudioRequestValidator requestValidator,
        IUserIdResolver userIdResolver)
    {
        _uploadAudioUseCase = uploadAudioUseCase;
        _getAudioByIdUseCase = getAudioByIdUseCase;
        _getAudiosByUserUseCase = getAudiosByUserUseCase;
        _requestValidator = requestValidator;
        _userIdResolver = userIdResolver;
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AudioDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AudioDetailsResponse>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _getAudioByIdUseCase.GetByIdAsync(new GetAudioByIdQuery(id), cancellationToken);
        if (result is null)
        {
            return NotFound();
        }

        var response = new AudioDetailsResponse(
            result.Id,
            result.UserId,
            result.OriginalFileName,
            result.MimeType,
            result.FileSize,
            result.FileUrl,
            result.UploadedAt,
            result.Summary,
            result.Transcription,
            result.Language);

        return Ok(response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AudioListItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<AudioListItemResponse>>> GetByUser(
        [FromQuery] string? userId,
        CancellationToken cancellationToken)
    {
        var resolvedUserId = _userIdResolver.Resolve(userId, null, Request.Headers);
        if (string.IsNullOrWhiteSpace(resolvedUserId))
        {
            return BadRequest("User id is required.");
        }

        var result = await _getAudiosByUserUseCase.GetByUserIdAsync(
            new GetAudiosByUserQuery(resolvedUserId),
            cancellationToken);

        var response = result
            .Select(item => new AudioListItemResponse(
                item.Id,
                item.UserId,
                item.OriginalFileName,
                item.MimeType,
                item.FileSize,
                item.FileUrl,
                item.UploadedAt,
                item.Summary,
                item.Language))
            .ToList();

        return Ok(response);
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UploadAudioResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UploadAudioResponse>> Upload(
        [FromForm] UploadAudioRequest request,
        [FromQuery] string? userId,
        CancellationToken cancellationToken)
    {
        _requestValidator.Validate(request);

        var resolvedUserId = _userIdResolver.Resolve(userId, request.UserId, Request.Headers);
        var file = request.File!;

        await using var content = file.OpenReadStream();

        var command = new UploadAudioCommand(
            resolvedUserId,
            file.FileName,
            file.ContentType,
            file.Length,
            content);

        var result = await _uploadAudioUseCase.UploadAsync(command, cancellationToken);
        var response = new UploadAudioResponse(result.Id, result.FileUrl, result.UploadedAt);

        return Created($"/api/audio/{result.Id}", response);
    }
}
