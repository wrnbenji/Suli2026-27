using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Menhely.Web.Models;
using Menhely.Web.Data;

namespace Menhely.Web.Controllers;

public class HomeController : Controller
{
    MenhelyContext _context;
    public HomeController(MenhelyContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
