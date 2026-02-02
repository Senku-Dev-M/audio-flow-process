namespace audio_processing_service.Adapters.In.WebApi.Filters;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public sealed class RequestCanceledExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not OperationCanceledException)
        {
            return;
        }

        if (!context.HttpContext.RequestAborted.IsCancellationRequested)
        {
            return;
        }

        context.Result = new StatusCodeResult(499);
        context.ExceptionHandled = true;
    }
}
