using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize(Roles = "Admin")] // Décommentez pour protéger l'API par rôle (comme pour le MVC)
    public class LivresApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public LivresApiController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: api/LivresApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Livre>>> GetLivres()
        {
            return await _db.Livres.ToListAsync();
        }

        // GET: api/LivresApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Livre>> GetLivre(int id)
        {
            var livre = await _db.Livres.FindAsync(id);

            if (livre == null)
            {
                return NotFound();
            }

            return livre;
        }

        // POST: api/LivresApi
        [HttpPost]
        public async Task<ActionResult<Livre>> PostLivre(Livre livre)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _db.Livres.Add(livre);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLivre), new { id = livre.Id }, livre);
        }

        // PUT: api/LivresApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLivre(int id, Livre livre)
        {
            if (id != livre.Id)
            {
                return BadRequest();
            }

            _db.Entry(livre).State = EntityState.Modified;

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LivreExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/LivresApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLivre(int id)
        {
            var livre = await _db.Livres.FindAsync(id);
            if (livre == null)
            {
                return NotFound();
            }

            _db.Livres.Remove(livre);
            await _db.SaveChangesAsync();

            return NoContent();
        }

        private bool LivreExists(int id)
        {
            return _db.Livres.Any(e => e.Id == id);
        }
    }
}