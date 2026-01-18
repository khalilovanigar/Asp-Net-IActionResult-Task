using System.Net;

namespace Lesson3_MiddlewareAndMvc.ActionResults;

public class StatusCodeResult : IActionResult
{
    private readonly int _statusCode;

    public StatusCodeResult(int statusCode)
    {
        _statusCode = statusCode;
    }

    public void ExecuteResult(HttpListenerContext context)
    {
        context.Response.StatusCode = _statusCode;
        context.Response.Close();
    }
}
