using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BiblioApp.Models;   // ← pour que "Livre" soit reconnu

namespace BiblioApp.Data
{
    public class ApplicationDbContext :
        IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ✅ La propriété qui manquait
        public DbSet<Livre> Livres { get; set; }
    }
}