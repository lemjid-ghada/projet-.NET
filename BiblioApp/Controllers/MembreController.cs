using BiblioApp.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Authorize(Roles = "Membre")] // Seul le membre peut y accéder
    public class MembreController : Controller
    {
        private readonly ApplicationDbContext _db;

        public MembreController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Tableau de bord du membre avec la liste des livres
        public async Task<IActionResult> Index(string? recherche)
        {
            var q = _db.Livres.AsQueryable();

            // Possibilité de chercher un livre
            if (!string.IsNullOrWhiteSpace(recherche))
            {
                q = q.Where(l => l.Titre.Contains(recherche) || l.Auteur.Contains(recherche));
            }

            ViewData["CurrentFilter"] = recherche;
            return View(await q.ToListAsync());
        }
    }
}