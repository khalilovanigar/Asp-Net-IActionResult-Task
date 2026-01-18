using System.Net;

namespace Lesson3_MiddlewareAndMvc.ActionResults;

public class RedirectResult : IActionResult
{
    private readonly string _url;

    public RedirectResult(string url)
    {
        _url = url;
    }

    public void ExecuteResult(HttpListenerContext context)
    {
        context.Response.StatusCode = 302;   // Redirect
        context.Response.Redirect(_url);
        context.Response.Close();
    }
}
