using BiblioApp.Data;
using BiblioApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BiblioApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Page d'accueil de l'admin
        public IActionResult Index() => View();

        // ---------------------------------------------------------
        // 1. LISTE DES UTILISATEURS
        // ---------------------------------------------------------
        public async Task<IActionResult> Utilisateurs()
        {
            var users = await _userManager.Users.ToListAsync();
            var model = new List<(IdentityUser User, string Role)>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.Add((user, string.Join(", ", roles)));
            }

            return View(model);
        }

        // ---------------------------------------------------------
        // 2. LISTE DES UTILISATEURS TRIÉS (REQUÊTE LINQ)
        // ---------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> UtilisateursTries()
        {
            var users = await _userManager.Users.ToListAsync();
            var liste = new List<(IdentityUser User, string Role, bool EstBloque)>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                bool estBloque = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow;
                liste.Add((user, string.Join(", ", roles), estBloque));
            }

            // Requête LINQ : Tri décroissant par email (Z vers A)
            var resultatTrie = liste
                .OrderByDescending(u => u.User.Email)
                .ToList();

            return View(resultatTrie);
        }

        // ---------------------------------------------------------
        // 3. AJOUTER UN UTILISATEUR (GET - Affichage du formulaire)
        // ---------------------------------------------------------
        [HttpGet]
        public IActionResult CreerUtilisateur()
        {
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return View();
        }

        // ---------------------------------------------------------
        // 4. AJOUTER UN UTILISATEUR (POST - Traitement)
        // ---------------------------------------------------------
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreerUtilisateur(CreerUtilisateurViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return View(model);
            }

            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, model.Role);

                TempData["Succes"] = $"L'utilisateur {model.Email} a été créé avec succès avec le rôle {model.Role}.";
                return RedirectToAction(nameof(Utilisateurs));
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
                return View(model);
            }
        }

        // ---------------------------------------------------------
        // 5. DÉSACTIVER UN COMPTE
        // ---------------------------------------------------------
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactiver(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Sécurité : empêcher l'admin de se désactiver lui-même
            if (user.Email == User.Identity?.Name)
            {
                TempData["Erreur"] = "Vous ne pouvez pas désactiver votre propre compte.";
                return RedirectToAction(nameof(Utilisateurs));
            }

            // On bloque le compte jusqu'en 9999
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            TempData["Succes"] = $"Le compte {user.Email} a été désactivé.";

            return RedirectToAction(nameof(Utilisateurs));
        }

        // ---------------------------------------------------------
        // 6. RÉACTIVER UN COMPTE
        // ---------------------------------------------------------
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Activer(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // On retire la date de blocage
            await _userManager.SetLockoutEndDateAsync(user, null);
            TempData["Succes"] = $"Le compte {user.Email} a été réactivé.";

            return RedirectToAction(nameof(Utilisateurs));
        }
    }
}