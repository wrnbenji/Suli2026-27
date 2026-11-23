using Menhely.Web.Data;
using Menhely.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Menhely.Web.Controllers
{
    public class FajokController : Controller
    {
        MenhelyContext _context;
        public FajokController(MenhelyContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Faj> fajokkList = _context.Fajok.Include(f => f.Allatok).ToList();
            return View(fajokkList);
            
        }
    }
}
