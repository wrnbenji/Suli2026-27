using Autokolcsonzo.Web.Data;
using Autokolcsonzo.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Autokolcsonzo.Web.Controllers
{
    public class AutokController : Controller
    {
        AutokolcsonzoContext _context;
        public AutokController(AutokolcsonzoContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {

            foreach(var auto in SzabadAutok())
            {
                Console.WriteLine($"{auto.Modell}, {auto.Marka}, ");
            }

            return View(_context.Autok.ToList());


        }

        

        public IActionResult Uj()
        {
            return View();
        }

        [HttpPost]
        
        public IActionResult Uj(Auto auto)
        {
            auto.Guid =  Guid.NewGuid();
            
            _context.Autok.Add(auto);
            _context.SaveChanges();
            return Redirect("Index");
        }

        public IActionResult Reszletek(Guid guid)
        {
            var auto = _context.Autok.FirstOrDefault(a => a.Guid == guid);
            if (auto == null)
            {
                return Redirect("Index");
            }
            return View(auto);
        }

        public List<Auto> SzabadAutok()
        {
            DateTime most = DateTime.Now;

            return _context.Autok
                .Where(a => !a.Kolcsonzesek.Any(k => k.Kezdet.AddDays(k.Napok) > most))
                .ToList();

            
        }
    }
}
