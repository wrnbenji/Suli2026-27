using Microsoft.AspNetCore.Mvc;

namespace Autokolcsonzo.Web.Controllers
{
    public class KolcsonzesekController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Kolcsonzes()
        {

            return View();
        }
    }
}
