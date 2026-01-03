using Microsoft.EntityFrameworkCore;
using GestionSalleSport_Web.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Ajouter les services au conteneur.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// 2. Activer les sessions (IMPORTANT pour le Login)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. Connexion à la base de données
builder.Services.AddDbContext<GestionSalleSportCompletContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MaConnexion")));

var app = builder.Build();

// 4. Configurer le pipeline HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// 5. Activer l'utilisation de la session (DOIT être avant MapControllerRoute)
app.UseSession();

// 6. Définition des routes
// On change le démarrage pour aller sur le Login par défaut
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");
// ... (votre code existant)

var cultureInfo = new System.Globalization.CultureInfo("fr-FR");
cultureInfo.NumberFormat.NumberDecimalSeparator = ",";
cultureInfo.NumberFormat.CurrencyDecimalSeparator = ",";

System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

app.Run();