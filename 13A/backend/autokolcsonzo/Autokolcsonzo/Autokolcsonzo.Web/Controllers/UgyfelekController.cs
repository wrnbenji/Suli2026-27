using Autokolcsonzo.Web.Data;
using Autokolcsonzo.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Autokolcsonzo.Web.Controllers
{
    public class UgyfelekController : Controller
    {
        AutokolcsonzoContext _context;

        public UgyfelekController(AutokolcsonzoContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Ugyfelek.ToList());
        }
        public IActionResult Uj()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Uj(Ugyfel ugyfel)
        {
            ugyfel.Guid = Guid.NewGuid();

            _context.Ugyfelek.Add(ugyfel);
            _context.SaveChanges();
            return Redirect("Index");
        }

        public IActionResult Reszletek(Guid guid)
        {
            var ugyfel = _context.Ugyfelek.FirstOrDefault(u => u.Guid == guid);
            if (ugyfel == null)
            {
                return Redirect("Index");
            }
            return View(ugyfel);
        }
    }
}
