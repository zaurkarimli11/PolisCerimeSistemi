using Microsoft.AspNetCore.Mvc;
using PolisCerimeSistemi.Models;
using System.Linq;

namespace PolisCerimeSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly CerimeContext _db;
        public HomeController(CerimeContext db) { _db = db; }

        public IActionResult Index() => View(_db.Cerimeler.ToList());

        public IActionResult YeniCerime() => View();

        [HttpPost]
        public IActionResult YeniCerime(Cerime yeni)
        {
            _db.Cerimeler.Add(yeni);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Ode(int id)
        {
            var c = _db.Cerimeler.Find(id);
            if (c != null) { c.Odenilib = true; _db.SaveChanges(); }
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            var c = _db.Cerimeler.Find(id);
            if (c != null) { _db.Cerimeler.Remove(c); _db.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}
