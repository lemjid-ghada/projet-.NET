using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BiblioApp.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC
builder.Services.AddControllersWithViews();

// 2. DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => { sqlOptions.EnableRetryOnFailure(); }
    )
);

// 3. Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// 4. Cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// ==========================================
// 🔥 AJOUTS POUR SWAGGER (CORRIGÉ)
// ==========================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "BiblioApp API",
        Version = "v1",
        Description = "API pour la gestion des livres de la bibliothèque"
    });
});
// ==========================================

var app = builder.Build();

// 5. Seed
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await RoleInitializer.InitializeAsync(services);
        await SeedData.InitializeAsync(services);
        app.Logger.LogInformation("Seed terminé.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Erreur lors du seed.");
        throw;
    }
}

// ==========================================
// 🔥 ACTIVATION DE SWAGGER
// ==========================================
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "BiblioApp API v1");
    // Optionnel : faire que Swagger soit la page d'accueil (route /)
    // c.RoutePrefix = string.Empty; 
});
// ==========================================

// 6. Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();