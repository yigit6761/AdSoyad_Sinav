using Microsoft.AspNetCore.Mvc;
using AdSoyad_Sinav.Models; // Buradaki Sanav hatası Sinav olarak düzeltildi!

namespace AdSoyad_Sinav.Controllers;

public class HomeController : Controller
{
    private readonly KampusContext _db;
    public HomeController(KampusContext db) { _db = db; }

    [HttpGet]
    public IActionResult Index() {
        return View(_db.Etkinlikler.OrderBy(e => e.Tarih).ToList());
    }

    [HttpPost]
    public IActionResult Ekle(Etkinlik yeniEtkinlik) {
        if (ModelState.IsValid) {
            _db.Etkinlikler.Add(yeniEtkinlik);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View("Index", _db.Etkinlikler.OrderBy(e => e.Tarih).ToList());
    }

    [HttpPost]
    public IActionResult Sil(int id) {
        var silinecek = _db.Etkinlikler.Find(id);
        if (silinecek != null) {
            _db.Etkinlikler.Remove(silinecek);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}