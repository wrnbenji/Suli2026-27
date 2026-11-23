using Menhely.Web.Data;
using Menhely.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Menhely.Web.Controllers
{
    public class AllatokController : Controller
    {
        MenhelyContext _context;
        public AllatokController(MenhelyContext context)
        {
            _context = context;
        }
        public IActionResult Index(int fajId)
        {
            if (fajId == 0)
            {

                List<Allat> allatokList = _context.Allatok.Include(f => f.Faj).OrderBy(n => n.Nev).ToList();
                return View(allatokList);
            }
            else
            {
                    List<Allat> fallatokList = _context.Allatok.Include(f => f.Faj).Where(i => i.FajId == fajId).OrderBy(n => n.Nev).ToList();
                   return View(fallatokList);
            }
        }
       


        public IActionResult Reszletek(int id)
        {

            Allat allat = _context.Allatok.Include(f => f.Faj).Include(g => g.Orokbefogadas).Where(i => i.Id == id).FirstOrDefault();
            return View(allat);
        }
        [HttpGet]
        public IActionResult Felvetel()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Felvetel(Allat uj)
        {
            if (ModelState.IsValid)
            {
                _context.Allatok.Add(uj);
                _context.SaveChanges();
               
                return RedirectToAction("Index");
            }
            return View();
        }
       

    }
    }

