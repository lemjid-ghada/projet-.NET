using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Authorize(Roles = "Admin,Bibliothecaire")]
    public class BibliothecaireController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BibliothecaireController(ApplicationDbContext db) => _db = db;

        // 1. Inventaire
        public async Task<IActionResult> Index(string? recherche)
        {
            var q = _db.Livres.AsQueryable();
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                q = q.Where(l => l.Titre.Contains(recherche) || l.Auteur.Contains(recherche) || (l.ISBN != null && l.ISBN.Contains(recherche)));
            }
            ViewData["CurrentFilter"] = recherche;
            return View(await q.ToListAsync());
        }

        // 2. Page Emprunts
        public async Task<IActionResult> Emprunts()
        {
            var livres = await _db.Livres.ToListAsync();
            return View(livres);
        }

        // 3. Emprunter
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Emprunter(int id)
        {
            var livre = await _db.Livres.FindAsync(id);
            if (livre == null) return NotFound();

            if (livre.NombreDisponibles <= 0)
            {
                TempData["Erreur"] = $"Le livre '{livre.Titre}' n'est plus disponible.";
                return RedirectToAction(nameof(Emprunts));
            }

            livre.NombreDisponibles--;
            if (livre.NombreDisponibles == 0) livre.Disponible = false;

            _db.Update(livre);
            await _db.SaveChangesAsync();
            TempData["Succes"] = $"L'emprunt du livre '{livre.Titre}' a été enregistré.";
            return RedirectToAction(nameof(Emprunts));
        }

        // 4. CRUD Create
        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Titre,Auteur,AnneePublication,Disponible,ISBN,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            if (livre.NombreDisponibles > livre.NombreExemplaires)
            {
                ModelState.AddModelError(nameof(Livre.NombreDisponibles), "Les exemplaires disponibles ne peuvent pas dépasser le nombre total.");
            }
            if (!ModelState.IsValid) return View(livre);

            _db.Livres.Add(livre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 5. CRUD Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _db.Livres.FindAsync(id);
            return livre == null ? NotFound() : View(livre);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Auteur,AnneePublication,Disponible,ISBN,NombreExemplaires,NombreDisponibles")] Livre livre)
        {
            if (id != livre.Id) return NotFound();
            if (livre.NombreDisponibles > livre.NombreExemplaires)
            {
                ModelState.AddModelError(nameof(Livre.NombreDisponibles), "Les exemplaires disponibles ne peuvent pas dépasser le nombre total.");
            }
            if (!ModelState.IsValid) return View(livre);

            _db.Update(livre);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 6. CRUD Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var livre = await _db.Livres.FirstOrDefaultAsync(l => l.Id == id);
            return livre == null ? NotFound() : View(livre);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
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