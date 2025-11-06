using Microsoft.AspNetCore.Mvc;

namespace AutheticationProjectWithEntity.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
