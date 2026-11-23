using Menhely.Web.Data;
using Menhely.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Menhely.Web.Controllers
{
    public class StatisztikaController : Controller
    {
      MenhelyContext _context;
            public StatisztikaController(MenhelyContext context)
            {
                _context = context;
            }
            public IActionResult Index()
            {
                

                    List<Orokbefogadas> allatokList = _context.Orokbefogadasok.Include(f => f.Allat).ThenInclude(i => i.Faj).OrderByDescending(n => n.Datum).ToList();
                    return View(allatokList);
               
               
            }
        
    }
}
