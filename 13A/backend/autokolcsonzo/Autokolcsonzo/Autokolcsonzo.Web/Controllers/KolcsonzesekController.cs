using Autokolcsonzo.Web.Data;
using Autokolcsonzo.Web.DTOs;
using Autokolcsonzo.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Autokolcsonzo.Web.Controllers
{
    public class KolcsonzesekController : Controller
    {
        AutokolcsonzoContext _context;
        public KolcsonzesekController(AutokolcsonzoContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Kolcsonzesek
                .Include(k => k.Auto)
                .ToList());
        }
        public IActionResult Kolcsonzes()
        {
            ViewData["ugyfelek"] = _context.Ugyfelek.Select(a => new UgyfelekNeveDTO { Nev = a.Nev, Guid = a.Guid }).ToList();
            ViewData["szabadAutok"] = _context.Autok.Include(Kolcsonzes => Kolcsonzes.Kolcsonzesek).Where(a => a.Kolcsonzesek.Any(k => k.Kezdet.AddDays(k.Napok) > DateTime.Now)).Select(a => new AutoDTO { guid = a.Guid, Modell = a.Modell, Marka = a.Marka }).ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Kolcsonzes(KolcsonzesDTO kolcsonzesDTO)
        {
            
            Kolcsonzes kolcsonzes = new Kolcsonzes
            {
                Guid = Guid.NewGuid(),
                UgyfelId = _context.Ugyfelek.FirstOrDefault(u => u.Guid == kolcsonzesDTO.UgyfelGuid).Id,
                AutoId = _context.Autok.FirstOrDefault(u => u.Guid == kolcsonzesDTO.AutoGuid).Id,
                Kezdet = kolcsonzesDTO.Kezdet,
                Napok = kolcsonzesDTO.Napok,
              
            };
            _context.Kolcsonzesek.Add(kolcsonzes);
            _context.SaveChanges();
            return Redirect("Index");
        }
        
            
          


       
    }
}
