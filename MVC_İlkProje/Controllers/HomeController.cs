using Microsoft.AspNetCore.Mvc;

namespace MVC_İlkProje.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
