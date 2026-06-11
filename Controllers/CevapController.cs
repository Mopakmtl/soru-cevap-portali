using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Controllers;

public class CevapController : Controller
{
    private readonly AppDbContext _db;

    public CevapController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public IActionResult AddAnswer(int soruId, string icerik)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Kullanici");

        var cevap = new Cevap
        {
            Icerik = icerik,
            SoruId = soruId,
            KullaniciId = userId.Value,
            Tarih = DateTime.Now,
            OnaylandiMi = false
        };
        _db.Cevaplar.Add(cevap);
        _db.SaveChanges();

        return RedirectToAction("Details", "Soru", new { id = soruId });
    }

    public IActionResult ApproveAnswer(int id)
    {
        var cevap = _db.Cevaplar.Include(c => c.Soru).FirstOrDefault(c => c.Id == id);
        if (cevap == null) return NotFound();

        var soruId = cevap.SoruId;

        var allAnswers = _db.Cevaplar.Where(c => c.SoruId == soruId).ToList();
        foreach (var a in allAnswers)
        {
            a.OnaylandiMi = false;
        }

        cevap.OnaylandiMi = true;
        cevap.Soru.CozulduMu = true;
        _db.SaveChanges();

        return RedirectToAction("Details", "Soru", new { id = soruId });
    }
}
