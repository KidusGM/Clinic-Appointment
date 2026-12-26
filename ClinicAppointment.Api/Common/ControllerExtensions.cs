using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointment.Api.Common;

public static class ControllerExtensions
{
    public static int CurrentUserId(this ControllerBase c) =>
        int.Parse(c.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public static ObjectResult Failure(this ControllerBase c, Error e)
    {
        var problem = new ProblemDetails { Title = e.Message, Status = e.Status };
        problem.Extensions["code"] = e.Code;
        problem.Extensions["traceId"] = c.HttpContext.TraceIdentifier;
        return new ObjectResult(problem) { StatusCode = e.Status };
    }

    public static ActionResult<T> ToResponse<T>(this ControllerBase c, Result<T> r, int success = 200) =>
        r.IsSuccess ? new ObjectResult(r.Value) { StatusCode = success } : c.Failure(r.Error!);
}
