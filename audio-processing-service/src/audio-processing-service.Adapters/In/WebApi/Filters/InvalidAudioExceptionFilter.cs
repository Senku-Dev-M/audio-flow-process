namespace audio_processing_service.Adapters.In.WebApi.Filters;

using audio_processing_service.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public sealed class InvalidAudioExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not InvalidAudioException exception)
        {
            return;
        }

        context.Result = new BadRequestObjectResult(exception.Message);
        context.ExceptionHandled = true;
    }
}
