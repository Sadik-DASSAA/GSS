using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionSalleSport_Web.Models;
using Microsoft.AspNetCore.Http;

namespace GestionSalleSport_Web.Controllers
{
    public class EspaceAdherentController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public EspaceAdherentController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. PAGE D'ACCUEIL (Profil avec QR Code)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            string userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            // On récupère l'adhérent avec ses contrats
            var adherent = await _context.Adherents
                .Include(a => a.Contrats)
                    .ThenInclude(c => c.IdTypeAbonnementNavigation)
                .FirstOrDefaultAsync(a => a.Email == userEmail);

            if (adherent == null) return RedirectToAction("Logout", "Account");

            // ✅ RÉCUPÉRATION DU CONTRAT ACTIF
            var contrat = adherent.Contrats
                .Where(c => c.EstActif == true && c.DateFinPrevue >= DateTime.Now)
                .OrderByDescending(c => c.DateFinPrevue)
                .FirstOrDefault();

            // Pour éviter les erreurs si la vue utilise Model.DateFinAbonnement mais que c'est null
            if (contrat != null)
            {
                // On "triche" un peu pour passer la date au Model si la propriété n'existe pas en base
                // Si votre Model Adherent n'a pas DateFinAbonnement, utilisez le ViewBag dans la vue
                ViewBag.DateFin = contrat.DateFinPrevue;

                // IMPORTANT : Si vous avez modifié le Model Adherent.cs pour ajouter DateFinAbonnement
                // adherent.DateFinAbonnement = contrat.DateFinPrevue; 
            }
            else
            {
                ViewBag.DateFin = DateTime.Now; // Expire
            }

            ViewBag.Contrat = contrat;
            ViewBag.TypeAbo = contrat?.IdTypeAbonnementNavigation?.Libelle ?? "Aucun abonnement actif";

            return View(adherent);
        }

        // ==========================================
        // 2. RÉSERVER (Affichage des cours)
        // ==========================================
        public async Task<IActionResult> Reserver(string activite, int? coach)
        {
            string userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail)) return RedirectToAction("Login", "Account");

            var adherent = await _context.Adherents.FirstOrDefaultAsync(a => a.Email == userEmail);
            if (adherent == null) return RedirectToAction("Logout", "Account");

            // ✅ CRUCIAL : On passe l'ID pour que la Vue sache si on est déjà inscrit
            ViewBag.AdherentId = adherent.IdAdherent;

            // Remplissage des listes déroulantes pour les filtres
            // Note: On utilise "activite" (string) car la value dans le HTML est le nom (Musculation, Yoga...)
            // Si vous préférez l'ID, changez le paramètre en int? idActivite
            ViewData["Coachs"] = new SelectList(_context.Coachs, "IdCoach", "Nom");

            // Requête de base avec les Inclusions nécessaires
            var query = _context.Seances
                .Include(s => s.IdActiviteNavigation)
                .Include(s => s.IdCoachNavigation)
                .Include(s => s.Reservations) // Important pour compter les places
                .AsQueryable();

            // --- FILTRES ---
            if (!string.IsNullOrEmpty(activite))
            {
                query = query.Where(s => s.IdActiviteNavigation.NomActivite.Contains(activite));
            }

            if (coach.HasValue)
            {
                query = query.Where(s => s.IdCoach == coach);
            }

            // Tri par jour et heure
            var seances = await query
                .OrderBy(s => s.JourSemaine)
                .ThenBy(s => s.HeureDebut)
                .ToListAsync();

            return View(seances);
        }

        // ==========================================
        // 3. ACTION : RÉSERVER UN COURS (POST)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> ReserverCours(int idSeance)
        {
            string userEmail = HttpContext.Session.GetString("UserEmail");
            var adherent = await _context.Adherents.FirstOrDefaultAsync(a => a.Email == userEmail);
            if (adherent == null) return RedirectToAction("Login", "Account");

            // A. Vérification Abonnement
            var contratValide = await _context.Contrats
                .AnyAsync(c => c.IdAdherent == adherent.IdAdherent && c.EstActif == true && c.DateFinPrevue >= DateTime.Now);

            if (!contratValide)
            {
                TempData["Erreur"] = "⛔ Impossible de réserver : Votre abonnement est expiré.";
                return RedirectToAction("Reserver");
            }

            // B. Vérification Capacité (Max 20)
            var seance = await _context.Seances.Include(s => s.Reservations).FirstOrDefaultAsync(s => s.IdSeance == idSeance);
            int capaciteMax = seance.CapaciteMax > 0 ? seance.CapaciteMax : 20;

            if (seance.Reservations.Count >= capaciteMax)
            {
                TempData["Erreur"] = "⛔ Désolé, ce cours est complet !";
                return RedirectToAction("Reserver");
            }

            // C. Vérification Déjà Inscrit
            bool dejaInscrit = await _context.Reservations.AnyAsync(r => r.IdSeance == idSeance && r.IdAdherent == adherent.IdAdherent);

            if (!dejaInscrit)
            {
                var resa = new Reservation
                {
                    IdSeance = idSeance,
                    IdAdherent = adherent.IdAdherent,
                    DateReservation = DateTime.Now,
                    EstPresent = false
                };
                _context.Add(resa);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "✅ Réservation confirmée avec succès !";
            }
            else
            {
                TempData["Erreur"] = "Vous êtes déjà inscrit à cette séance.";
            }

            return RedirectToAction("Reserver");
        }

        // ==========================================
        // 4. ACTION : ANNULER RÉSERVATION (POST) - NOUVEAU !
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AnnulerReservation(int idSeance)
        {
            string userEmail = HttpContext.Session.GetString("UserEmail");
            var adherent = await _context.Adherents.FirstOrDefaultAsync(a => a.Email == userEmail);

            if (adherent == null) return RedirectToAction("Login", "Account");

            // On cherche la réservation correspondante
            var resa = await _context.Reservations
                .FirstOrDefaultAsync(r => r.IdSeance == idSeance && r.IdAdherent == adherent.IdAdherent);

            if (resa != null)
            {
                _context.Reservations.Remove(resa);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "🗑️ Inscription annulée.";
            }
            else
            {
                TempData["Erreur"] = "Réservation introuvable.";
            }

            return RedirectToAction("Reserver");
        }

        // ==========================================
        // 5. HISTORIQUE
        // ==========================================
        public async Task<IActionResult> Historique()
        {
            string userEmail = HttpContext.Session.GetString("UserEmail");
            var adherent = await _context.Adherents.FirstOrDefaultAsync(a => a.Email == userEmail);
            if (adherent == null) return RedirectToAction("Login", "Account");

            var historique = await _context.Reservations
                .Include(r => r.IdSeanceNavigation).ThenInclude(s => s.IdActiviteNavigation)
                .Include(r => r.IdSeanceNavigation).ThenInclude(s => s.IdCoachNavigation)
                .Where(r => r.IdAdherent == adherent.IdAdherent)
                .OrderByDescending(r => r.DateReservation) // Plus récent en premier
                .ToListAsync();

            return View(historique);
        }
    }
}