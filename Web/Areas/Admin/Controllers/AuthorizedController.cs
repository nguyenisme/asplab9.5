using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.Admin.Controllers
{
    public class AuthorizedController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
