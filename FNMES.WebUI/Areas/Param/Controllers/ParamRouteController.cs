using Microsoft.AspNetCore.Mvc;

namespace FNMES.WebUI.Areas.Param.Controllers
{
    public class ParamRouteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
