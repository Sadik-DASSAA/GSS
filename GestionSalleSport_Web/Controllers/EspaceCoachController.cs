using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionSalleSport_Web.Models;
using Microsoft.AspNetCore.Http;

namespace GestionSalleSport_Web.Controllers
{
    public class EspaceCoachController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public EspaceCoachController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. MON PLANNING (Accueil du Coach)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            // 1. Sécurité
            if (HttpContext.Session.GetString("UserRole") != "Coach")
                return RedirectToAction("Login", "Account");

            string email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Login", "Account");

            // 2. Récupérer le coach
            var coach = await _context.Coachs.FirstOrDefaultAsync(c => c.Email == email);
            if (coach == null) return RedirectToAction("Login", "Account");

            ViewBag.CoachNom = coach.Prenom + " " + coach.Nom;

            // 3. Récupérer les séances (CORRECTION ICI)
            // On a supprimé ".DateHeure" qui n'existait pas
            var mesSeances = await _context.Seances
                .Include(s => s.Reservations)
                .Include(s => s.IdActiviteNavigation)
                .Where(s => s.IdCoach == coach.IdCoach) // Filtre par coach
                .OrderBy(s => s.JourSemaine)            // Tri par jour
                .ThenBy(s => s.HeureDebut)              // Tri par heure
                .ToListAsync();

            return View(mesSeances);
        }

        // ==========================================
        // 2. FEUILLE DE PRÉSENCE (Détails des inscrits)
        // ==========================================
        public async Task<IActionResult> DetailsCours(int id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Coach")
                return RedirectToAction("Login", "Account");

            string email = HttpContext.Session.GetString("UserEmail");
            var coach = await _context.Coachs.FirstOrDefaultAsync(c => c.Email == email);

            // Chargement de la séance et des élèves inscrits
            var seance = await _context.Seances
                .Include(s => s.IdActiviteNavigation)
                // IMPORTANT : Charger les réservations ET les adhérents
                .Include(s => s.Reservations)
                    .ThenInclude(r => r.IdAdherentNavigation)
                .FirstOrDefaultAsync(s => s.IdSeance == id && s.IdCoach == coach.IdCoach);

            if (seance == null) return NotFound("Séance introuvable.");

            return View(seance);
        }

        // ==========================================
        // 3. ACTION AJAX : Marquer la présence
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> TogglePresence(int idReservation)
        {
            if (HttpContext.Session.GetString("UserRole") != "Coach") return Unauthorized();

            var resa = await _context.Reservations.FindAsync(idReservation);
            if (resa == null) return NotFound();

            resa.EstPresent = !resa.EstPresent;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, nouveauStatut = resa.EstPresent });
        }
    }
}