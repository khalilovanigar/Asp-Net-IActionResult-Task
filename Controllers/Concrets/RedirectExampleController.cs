using Lesson3_MiddlewareAndMvc.Controllers.Abstract;
using Lesson3_MiddlewareAndMvc.ActionResults;

public class RedirectExampleController : Controller
{
    public IActionResult Index()
    {
        return new RedirectResult("/viewexample/index");
    }
}
