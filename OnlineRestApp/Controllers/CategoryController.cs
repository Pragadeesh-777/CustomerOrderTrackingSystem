using Microsoft.AspNetCore.Mvc;

namespace OnlineRestApp.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
