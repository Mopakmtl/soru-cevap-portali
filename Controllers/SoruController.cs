using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Controllers;

public class SoruController : Controller
{
    private readonly AppDbContext _db;

    public SoruController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Kullanici");

        var sorular = _db.Sorular.Include(s => s.Kullanici).Include(s => s.Cevaplar)
            .Where(s => s.KullaniciId == userId.Value)
            .OrderByDescending(s => s.Tarih).ToList();
        return View(sorular);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(string baslik, string icerik)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Kullanici");

        var soru = new Soru
        {
            Baslik = baslik,
            Icerik = icerik,
            Tarih = DateTime.Now,
            KullaniciId = userId.Value,
            CozulduMu = false
        };
        _db.Sorular.Add(soru);
        _db.SaveChanges();

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Details(int id)
    {
        var soru = _db.Sorular.Include(s => s.Kullanici)
            .Include(s => s.Cevaplar).ThenInclude(c => c.Kullanici)
            .FirstOrDefault(s => s.Id == id);
        if (soru == null) return NotFound();
        return View(soru);
    }

    public IActionResult Edit(int id)
    {
        var soru = _db.Sorular.Find(id);
        if (soru == null) return NotFound();
        return View(soru);
    }

    [HttpPost]
    public IActionResult Edit(Soru soru)
    {
        _db.Sorular.Update(soru);
        _db.SaveChanges();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Delete(int id)
    {
        var soru = _db.Sorular.Find(id);
        if (soru != null)
        {
            _db.Sorular.Remove(soru);
            _db.SaveChanges();
        }
        return RedirectToAction("Index", "Home");
    }
}
