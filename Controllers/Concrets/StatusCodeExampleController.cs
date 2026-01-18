using Lesson3_MiddlewareAndMvc.ActionResults;
using Lesson3_MiddlewareAndMvc.Controllers.Abstract;

public class StatusCodeExampleController : Controller
{
    public IActionResult Index()
    {
        return new StatusCodeResult(404);
    }
}
