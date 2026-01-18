using Lesson3_MiddlewareAndMvc.ActionResults;
using Lesson3_MiddlewareAndMvc.Controllers.Abstract;

public class ViewExampleController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
