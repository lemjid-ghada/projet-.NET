using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Authorize]                               // 1. classe protégée
    public class LivresController : Controller
    {
        private readonly ApplicationDbContext _db;
        public LivresController(ApplicationDbContext db) => _db = db;

        [AllowAnonymous]                      // 2. lecture publique
        public async Task<IActionResult> Index(string? recherche)
        {
            var q = _db.Livres.AsQueryable();
            if (!string.IsNullOrWhiteSpace(recherche))
                q = q.Where(l => l.Titre.Contains(recherche) || l.Auteur.Contains(recherche));
            return View(await q.ToListAsync());
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _db.Livres.FirstOrDefaultAsync(l => l.Id == id);
            return livre == null ? NotFound() : View(livre);
        }

        [Authorize(Roles = "Admin")]          // 3. écriture réservée
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [Bind("Titre,Auteur,AnneePublication,Disponible,ISBN,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            if (!ModelState.IsValid) return View(livre);
            _db.Livres.Add(livre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _db.Livres.FindAsync(id);
            return livre == null ? NotFound() : View(livre);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Titre,Auteur,AnneePublication,Disponible,ISBN,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            if (id != livre.Id) return NotFound();
            if (!ModelState.IsValid) return View(livre);
            _db.Update(livre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _db.Livres.FirstOrDefaultAsync(l => l.Id == id);
            return livre == null ? NotFound() : View(livre);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var livre = await _db.Livres.FindAsync(id);
            if (livre != null)
            {
                _db.Livres.Remove(livre);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}