using System.Diagnostics;

namespace ClinicAppointment.Api.Middleware;

public class RequestLogging(RequestDelegate next, ILogger<RequestLogging> log)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        var id = Guid.NewGuid().ToString("N");
        ctx.TraceIdentifier = id;
        ctx.Response.Headers["X-Correlation-ID"] = id;
        var timer = Stopwatch.StartNew();

        using (log.BeginScope("CorrelationId:{CorrelationId}", id))
        {
            await next(ctx);
            log.LogInformation("{Method} {Path} {Status} {Duration}ms",
                ctx.Request.Method, ctx.Request.Path, ctx.Response.StatusCode,
                timer.ElapsedMilliseconds);
        }
    }
}