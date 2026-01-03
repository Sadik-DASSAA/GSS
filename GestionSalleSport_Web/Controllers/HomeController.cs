using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionSalleSport_Web.Models;
using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Http;

namespace GestionSalleSport_Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public HomeController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. VÉRIFICATION DU RÔLE
            string role = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(role)) return RedirectToAction("Login", "Account");

            if (role == "Adherent")
            {
                return RedirectToAction("Index", "EspaceAdherent");
            }
            else if (role == "Coach")
            {
                return RedirectToAction("Index", "EspaceCoach");
            }

            // ===========================================================
            // --- 1. LES 4 CARTES DU HAUT ---
            // ===========================================================

            // Carte 1 : Adhérents Total
            ViewBag.TotalAdherents = await _context.Adherents.CountAsync();

            // Carte 2 : Chiffre d'Affaires (Mois en cours)
            DateTime debutMois = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            // Correction : On utilise (decimal?) pour gérer le cas où la somme est vide (null) -> renvoie 0
            var caMois = await _context.Paiements
                .Where(p => p.DatePaiement >= debutMois)
                .SumAsync(p => (decimal?)p.Montant) ?? 0;

            ViewBag.ChiffreAffaires = caMois;

            // Carte 3 : Séances Aujourd'hui
            var culture = new CultureInfo("fr-FR");
            string jourActuel = culture.DateTimeFormat.GetDayName(DateTime.Now.DayOfWeek);
            jourActuel = char.ToUpper(jourActuel[0]) + jourActuel.Substring(1);

            // J'ai renommé la variable ici pour correspondre à la Vue (@ViewBag.SeancesCount)
            ViewBag.SeancesCount = await _context.Seances
                .Where(s => s.JourSemaine == jourActuel)
                .CountAsync();

            // Carte 4 : À Renouveler (J-30) - C'était manquant
            ViewBag.RenouvellementCount = await _context.Contrats
                .CountAsync(c => c.EstActif == true
                                 && c.DateFinPrevue <= DateTime.Now.AddDays(30)
                                 && c.DateFinPrevue >= DateTime.Now);

            // ===========================================================
            // --- 2. LISTE DES FINS DE CONTRATS (Tableau) ---
            // ===========================================================
            // On récupère la liste détaillée pour l'afficher dans le tableau
            ViewBag.FinsContrats = await _context.Contrats
                .Include(c => c.IdAdherentNavigation)
                .Include(c => c.IdTypeAbonnementNavigation)
                .Where(c => c.EstActif == true
                            && c.DateFinPrevue <= DateTime.Today.AddDays(30)
                            && c.DateFinPrevue >= DateTime.Today)
                .OrderBy(c => c.DateFinPrevue)
                .Take(5) // On limite à 5 pour l'affichage
                .ToListAsync();

            // ===========================================================
            // --- 3. GRAPHIQUE : RÉPARTITION DES ABONNEMENTS ---
            // ===========================================================
            var statsAbonnements = await _context.Contrats
                .Where(c => c.EstActif == true) // Uniquement les contrats actifs
                .Include(c => c.IdTypeAbonnementNavigation)
                .GroupBy(c => c.IdTypeAbonnementNavigation.Libelle)
                .Select(g => new {
                    Label = g.Key ?? "Autre",
                    Count = g.Count()
                })
                .ToListAsync();

            ViewBag.ChartLabels = statsAbonnements.Select(s => s.Label).ToList();
            ViewBag.ChartData = statsAbonnements.Select(s => s.Count).ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}