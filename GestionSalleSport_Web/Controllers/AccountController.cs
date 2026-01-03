using Microsoft.AspNetCore.Mvc;
using GestionSalleSport_Web.Models;
using Microsoft.AspNetCore.Http; 
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GestionSalleSport_Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public AccountController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // GET: Affiche la page de login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Vérifie le mot de passe
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // On cherche l'utilisateur
            var user = _context.Utilisateurs
                .FirstOrDefault(u => u.Email == email && u.MotDePasse == password);

            if (user != null)
            {
                // 1. On enregistre la session
                HttpContext.Session.SetInt32("UserId", user.IdUtilisateur);
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", user.Role);

                // 2. ROUTAGE INTELLIGENT (CORRECTION ICI)
                // Au lieu d'envoyer tout le monde vers "Home", on trie tout de suite :
                
                if (user.Role == "Coach")
                {
                    // ✅ Le Coach va vers son nouvel Espace
                    return RedirectToAction("Index", "EspaceCoach");
                }
                else if (user.Role == "Adherent")
                {
                    // ✅ L'Adhérent va vers son Espace
                    return RedirectToAction("Index", "EspaceAdherent");
                }
                else
                {
                    // ✅ L'Admin reste sur l'accueil principal
                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Email ou mot de passe incorrect";
            return View();
        }

        // ---------------------------------------------------------
        // GESTION DE L'INSCRIPTION (Register)
        // ---------------------------------------------------------

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Adherent adherent, string motDePasse)
        {
            // A. Vérifier si l'email existe déjà
            if (_context.Utilisateurs.Any(u => u.Email == adherent.Email))
            {
                ViewBag.Erreur = "Cet email est déjà utilisé. Essayez de vous connecter.";
                return View(adherent);
            }

            if (ModelState.IsValid)
            {
                // B. Récupérer ou Créer le Rôle "Adherent"
                var roleAdherent = _context.Roles.FirstOrDefault(r => r.Libelle == "Adherent");
                if (roleAdherent == null)
                {
                    roleAdherent = new Role { Libelle = "Adherent" };
                    _context.Roles.Add(roleAdherent);
                    await _context.SaveChangesAsync();
                }

                // C. Configuration par défaut de l'adhérent
                if (adherent.DateNaissance == DateTime.MinValue)
                {
                    adherent.DateNaissance = new DateTime(2000, 1, 1);
                }
                adherent.Matricule = "ADH-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                adherent.DateInscription = DateTime.Now;

                _context.Adherents.Add(adherent);
                await _context.SaveChangesAsync();

                // D. Créer le compte UTILISATEUR
                var nouveauCompte = new Utilisateur
                {
                    Nom = adherent.Nom,
                    Prenom = adherent.Prenom,
                    Email = adherent.Email,
                    MotDePasse = motDePasse,
                    IdRole = roleAdherent.IdRole,
                    Role = "Adherent"
                };

                _context.Utilisateurs.Add(nouveauCompte);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "✅ Compte créé avec succès ! Connectez-vous maintenant.";
                return RedirectToAction("Login");
            }

            return View(adherent);
        }

        // Action pour se déconnecter
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}