using AllatokMenhely.DTO;
using AllatokMenhely.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AllatokMenhely.Controllers
{
    public class OrokbeadasController : Controller
    {
        OrokbeadasContext _context;
        public OrokbeadasController(OrokbeadasContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Index()
        {

            List<AllatokDTO> allatokListaja = _context.Allatoks.Include(f=> f.Faj).Select(x => new AllatokDTO { Faj= x.Faj.Nev, Nev= x.Nev, Guid= x.Guid, Leiras= x.Leiras, Orokbeadva = x.Orokbeadva}).Where(x => !x.Orokbeadva).ToList();

            ViewData["allatok"] = allatokListaja;


            return View();
        }

        [HttpPost]
        public IActionResult Index(Orokbeadasok o)
        {

            var kiv = Request.Form["allatok"];
            o.Datum = DateOnly.FromDateTime(DateTime.Now);
            Allatok allat = _context.Allatoks.FirstOrDefault(a => a.Guid.ToString() == kiv.ToString());
            Console.WriteLine(allat.Nev);

            o.Allat = allat;
           
            allat.Orokbeadva = true;
            o.AllatId = allat.Id;
            _context.Orokbeadasoks.Add(o);
            _context.SaveChanges();
            

            return RedirectToAction("Index", "Orokbeadas");
        }
    }
}
