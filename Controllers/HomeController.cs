using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortal.Models;
using SoruCevapPortal.Data;
using Microsoft.EntityFrameworkCore;

namespace SoruCevapPortal.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _db;

    public HomeController(ILogger<HomeController> logger, AppDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public IActionResult Index(string ara = "")
    {
        var sorular = _db.Sorular.Include(s => s.Kullanici).Include(s => s.Cevaplar).AsQueryable();

        if (!string.IsNullOrEmpty(ara))
        {
            sorular = sorular.Where(s => s.Baslik.Contains(ara) || s.Icerik.Contains(ara));
            ViewBag.SearchTerm = ara;
        }

        sorular = sorular.OrderByDescending(s => s.Tarih);
        return View(sorular.ToList());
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
