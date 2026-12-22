using GestionScolarite.Data;
using GestionScolarite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GestionScolarite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ScolariteContext _context;

        public HomeController(ScolariteContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["NbEtudiants"] = await _context.Etudiants.CountAsync();
            ViewData["NbFilieres"] = await _context.Filieres.CountAsync();
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}