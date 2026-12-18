using BiblioApp.Data;
using BiblioApp.Models;                       // ✅ OBLIGATOIRE pour "Livre"
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        // --- 1) Création des comptes de test ---
        var comptes = new (string Email, string Pwd, string Role)[]
        {
            ("admin@biblioapp.local",   "Admin@123456",   "Admin"),
            ("biblio@biblioapp.local",  "Biblio@123456",  "Bibliothecaire"),
            ("membre@biblioapp.local",  "Membre@123456",  "Membre"),
        };

        foreach (var c in comptes)
        {
            var user = await userManager.FindByEmailAsync(c.Email);
            if (user == null)
            {
                user = new IdentityUser { UserName = c.Email, Email = c.Email, EmailConfirmed = true };
                await userManager.CreateAsync(user, c.Pwd);
            }
            if (!await userManager.IsInRoleAsync(user, c.Role))
                await userManager.AddToRoleAsync(user, c.Role);
        }

        // --- 2) Trois ouvrages initiaux (section 2.3) ---
        var db = services.GetRequiredService<ApplicationDbContext>();
        if (!db.Livres.Any())
        {
            db.Livres.AddRange(
                new Livre { Titre = "Le Petit Prince", Auteur = "Saint-Exupéry", AnneePublication = 1943 },
                new Livre { Titre = "1984", Auteur = "Orwell", AnneePublication = 1949 },
                new Livre { Titre = "Germinal", Auteur = "Zola", AnneePublication = 1885 }
            );
            await db.SaveChangesAsync();
        }
    }
}