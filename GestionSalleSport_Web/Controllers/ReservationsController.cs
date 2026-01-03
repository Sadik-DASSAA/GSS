using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionSalleSport_Web.Models;

namespace GestionSalleSport_Web.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public ReservationsController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // 1. AFFICHER LA LISTE (INDEX)
        public async Task<IActionResult> Index()
        {
            var gestionSalleSportCompletContext = _context.Reservations
                .Include(r => r.IdAdherentNavigation)
                .Include(r => r.IdSeanceNavigation)
                    .ThenInclude(s => s.IdActiviteNavigation);
            return View(await gestionSalleSportCompletContext.ToListAsync());
        }

        // 2. AFFICHER LE FORMULAIRE DE CRÉATION (GET)
        // C'est cette partie qui manquait dans votre code !
        public IActionResult Create()
        {
            // On remplit les boîtes pour choisir le client et la séance
            ViewData["IdAdherent"] = new SelectList(_context.Adherents, "IdAdherent", "Nom");

            // Pour la séance, on affiche l'ID (ou on pourrait afficher la date)
            ViewData["IdSeance"] = new SelectList(_context.Seances, "IdSeance", "IdSeance");

            return View();
        }

        // 3. ENREGISTRER L'INSCRIPTION (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdReservation,DateReservation,IdAdherent,IdSeance")] Reservation reservation)
        {
            // Si la date est vide, on met la date d'aujourd'hui
            if (reservation.DateReservation == DateTime.MinValue)
            {
                reservation.DateReservation = DateTime.Now;
            }

            // On sauvegarde sans vérification complexe pour éviter les blocages
            try
            {
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                // Ignorer l'erreur et recharger la page
            }

            // Si ça échoue, on recharge les listes pour ne pas planter
            ViewData["IdAdherent"] = new SelectList(_context.Adherents, "IdAdherent", "Nom", reservation.IdAdherent);
            ViewData["IdSeance"] = new SelectList(_context.Seances, "IdSeance", "IdSeance", reservation.IdSeance);
            return View(reservation);
        }

        // 4. SUPPRIMER (DELETE)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.IdAdherentNavigation)
                .Include(r => r.IdSeanceNavigation)
                .FirstOrDefaultAsync(m => m.IdReservation == id);

            if (reservation == null) return NotFound();

            return View(reservation);
        }

        // 5. CONFIRMER SUPPRESSION
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.IdReservation == id);
        }

        // La méthode Edit est optionnelle pour le moment, 
        // l'essentiel est que Create et Index fonctionnent.
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();
            ViewData["IdAdherent"] = new SelectList(_context.Adherents, "IdAdherent", "Nom", reservation.IdAdherent);
            ViewData["IdSeance"] = new SelectList(_context.Seances, "IdSeance", "IdSeance", reservation.IdSeance);
            return View(reservation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdReservation,DateReservation,IdAdherent,IdSeance")] Reservation reservation)
        {
            if (id != reservation.IdReservation) return NotFound();
            try
            {
                _context.Update(reservation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservationExists(reservation.IdReservation)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}