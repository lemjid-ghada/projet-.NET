using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Bibliothecaire")]  // Décommentez si vous voulez sécuriser l'API
    public class EmpruntsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public EmpruntsApiController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ---------------------------------------------------------
        // NOUVEAU : GET - Liste des livres et de leur stock
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetStock()
        {
            var livres = await _db.Livres
                .Select(l => new
                {
                    l.Id,
                    l.Titre,
                    l.Auteur,
                    l.NombreExemplaires,
                    l.NombreDisponibles,
                    EstDisponible = l.NombreDisponibles > 0
                })
                .ToListAsync();

            return Ok(livres);
        }

        // ---------------------------------------------------------
        // POST - Enregistrer un emprunt
        // ---------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> EmprunterLivre([FromBody] EmpruntRequest request)
        {
            if (request == null || request.LivreId <= 0)
            {
                return BadRequest("Les données de la requête sont invalides.");
            }

            var livre = await _db.Livres.FindAsync(request.LivreId);
            if (livre == null)
            {
                return NotFound($"Le livre avec l'ID {request.LivreId} n'existe pas.");
            }

            if (livre.NombreDisponibles <= 0)
            {
                return BadRequest($"Le livre '{livre.Titre}' n'est plus disponible pour l'emprunt.");
            }

            // Décrémentation du stock
            livre.NombreDisponibles--;
            if (livre.NombreDisponibles == 0)
            {
                livre.Disponible = false;
            }

            _db.Update(livre);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                Message = "Emprunt enregistré avec succès.",
                Livre = livre.Titre,
                Emprunteur = request.NomEmprunteur,
                StockRestant = livre.NombreDisponibles
            });
        }
    }
}