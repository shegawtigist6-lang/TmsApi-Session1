using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using FluentValidation;

namespace TmsApi.Filters;

public class AuditLogFilter : IActionFilter
{
    private readonly ILogger<AuditLogFilter> _logger;

    public AuditLogFilter(ILogger<AuditLogFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var route = context.HttpContext.Request.Path;
        var method = context.HttpContext.Request.Method;
        _logger.LogInformation("TMS API call: {Method} {Route}", method, route);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var status = context.HttpContext.Response.StatusCode;

        if (context.Exception is not null)
        {
            status = context.Exception is ValidationException
                ? StatusCodes.Status400BadRequest
                : StatusCodes.Status500InternalServerError;
        }

        _logger.LogInformation("TMS API response: {StatusCode}", status);
    }
}