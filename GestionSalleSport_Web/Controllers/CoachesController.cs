using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionSalleSport_Web.Models;
using Microsoft.AspNetCore.Http; // Nécessaire pour HttpContext

namespace GestionSalleSport_Web.Controllers
{
    public class CoachesController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public CoachesController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // GET: Coaches
        public async Task<IActionResult> Index()
        {
            return View(await _context.Coachs.ToListAsync());
        }

        // GET: Coaches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var coach = await _context.Coachs.FirstOrDefaultAsync(m => m.IdCoach == id);
            if (coach == null) return NotFound();

            return View(coach);
        }

        // GET: Coaches/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCoach,Nom,Prenom,Email,Telephone,Specialite,MotDePasseTemporaire")] Coach coach)
        {
            // 1. ASTUCE : On supprime l'erreur de validation "Email invalide"
            ModelState.Remove("Email");

            // 2. On ajoute manuellement le suffixe @gym.ma
            if (!string.IsNullOrEmpty(coach.Email) && !coach.Email.Contains("@"))
            {
                coach.Email = coach.Email + "@gym.ma";
            }

            // 3. On revérifie si tout est valide maintenant que l'email est complet
            if (ModelState.IsValid)
            {
                // A. Vérifier les doublons
                bool emailExiste = _context.Utilisateurs.Any(u => u.Email == coach.Email);
                if (emailExiste)
                {
                    ModelState.AddModelError("Email", "Cet email (@gym.ma) est déjà utilisé.");
                    return View(coach);
                }

                // B. Gérer le Rôle
                var roleCoach = _context.Roles.FirstOrDefault(r => r.Libelle == "Coach");
                if (roleCoach == null)
                {
                    roleCoach = new Role { Libelle = "Coach" };
                    _context.Roles.Add(roleCoach);
                    await _context.SaveChangesAsync();
                }

                // C. Enregistrer le Coach
                _context.Add(coach);
                await _context.SaveChangesAsync();

                // D. Créer l'utilisateur avec le Mot de Passe choisi
                var nouveauCompte = new Utilisateur
                {
                    Email = coach.Email,
                    MotDePasse = !string.IsNullOrEmpty(coach.MotDePasseTemporaire) ? coach.MotDePasseTemporaire : "Gym2025!",
                    Nom = coach.Nom ?? "Coach",
                    Prenom = coach.Prenom ?? "Coach",
                    IdRole = roleCoach.IdRole,
                    Role = "Coach"
                };

                _context.Utilisateurs.Add(nouveauCompte);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(coach);
        }

        // GET: Coaches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var coach = await _context.Coachs.FindAsync(id);
            if (coach == null) return NotFound();

            return View(coach);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCoach,Nom,Prenom,Email,Specialite,Telephone,MotDePasseTemporaire")] Coach coach)
        {
            if (id != coach.IdCoach) return NotFound();

            // On retire l'erreur Email car le champ est désactivé/caché
            ModelState.Remove("Email");

            if (ModelState.IsValid)
            {
                try
                {
                    // 1. MISE À JOUR DU COACH
                    _context.Update(coach);
                    await _context.SaveChangesAsync();

                    // 2. MISE À JOUR DU COMPTE UTILISATEUR (LOGIN)
                    var userLie = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == coach.Email);

                    if (userLie != null)
                    {
                        userLie.Nom = coach.Nom;
                        userLie.Prenom = coach.Prenom;

                        // Si un nouveau mot de passe a été saisi, on le change
                        if (!string.IsNullOrEmpty(coach.MotDePasseTemporaire))
                        {
                            userLie.MotDePasse = coach.MotDePasseTemporaire;
                        }

                        _context.Update(userLie);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CoachExists(coach.IdCoach)) return NotFound();
                    else throw;
                }

                // ✅ CORRECTION CRITIQUE ICI :
                // On vérifie directement la session (et non plus User.Identity)
                string role = HttpContext.Session.GetString("UserRole");

                if (role == "Coach")
                {
                    // Si c'est un coach, retour au Dashboard
                    return RedirectToAction("CoachDashboard", "Home");
                }
                else
                {
                    // Si c'est un Admin, retour à la liste
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(coach);
        }

        // GET: Coaches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var coach = await _context.Coachs.FirstOrDefaultAsync(m => m.IdCoach == id);
            if (coach == null) return NotFound();

            return View(coach);
        }

        // POST: Coaches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var coach = await _context.Coachs.FindAsync(id);
            if (coach == null) return RedirectToAction(nameof(Index));

            try
            {
                _context.Coachs.Remove(coach);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ViewBag.Erreur = "⚠️ Impossible de supprimer ce coach car il a des séances ou un compte lié.";
                return View("Delete", coach);
            }
        }

        private bool CoachExists(int id)
        {
            return _context.Coachs.Any(e => e.IdCoach == id);
        }
    }
}