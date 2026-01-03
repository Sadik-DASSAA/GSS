using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionSalleSport_Web.Models;
using System.Globalization;

namespace GestionSalleSport_Web.Controllers
{
    public class ContratsController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public ContratsController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // ==========================================
        // INDEX
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var contrats = _context.Contrats
                .Include(c => c.IdAdherentNavigation)
                .Include(c => c.IdTypeAbonnementNavigation);
            return View(await contrats.ToListAsync());
        }

        // ==========================================
        // ✅ DETAILS : L'action qui manquait pour corriger l'erreur 404
        // ==========================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var contrat = await _context.Contrats
                .Include(c => c.IdAdherentNavigation)
                .Include(c => c.IdTypeAbonnementNavigation)
                .Include(c => c.Paiements) // On inclut les paiements pour voir l'historique
                .FirstOrDefaultAsync(m => m.IdContrat == id);

            if (contrat == null) return NotFound();

            return View(contrat);
        }

        // ==========================================
        // RECU
        // ==========================================
        public async Task<IActionResult> Recu(int id)
        {
            var contrat = await _context.Contrats
                .Include(c => c.IdAdherentNavigation)
                .Include(c => c.IdTypeAbonnementNavigation)
                .FirstOrDefaultAsync(m => m.IdContrat == id);

            return contrat == null ? NotFound() : View(contrat);
        }

        // ==========================================
        // CREATE (GET)
        // ==========================================
        public IActionResult Create()
        {
            ViewData["IdAdherent"] = new SelectList(_context.Adherents.Select(a => new { a.IdAdherent, Nom = a.Nom + " " + a.Prenom }), "IdAdherent", "Nom");
            ViewData["IdTypeAbonnement"] = new SelectList(_context.TypesAbonnements, "IdTypeAbonnement", "Libelle");
            return View();
        }

        // ==========================================
        // CREATE (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("IdAdherent,IdTypeAbonnement,DateDebut,DateFinPrevue")] Contrat contrat)
        {
            if (contrat.IdAdherent != 0 && contrat.IdTypeAbonnement != 0)
            {
                // Récupération automatique du prix pour éviter les erreurs de saisie
                var typeAbo = _context.TypesAbonnements.Find(contrat.IdTypeAbonnement);
                decimal montantAEnvoyer = typeAbo != null ? typeAbo.PrixMensuel : 0;

                return RedirectToAction("Create", "Paiements", new
                {
                    idAdherent = contrat.IdAdherent,
                    idTypeAbo = contrat.IdTypeAbonnement,
                    dateDeb = contrat.DateDebut.ToString("yyyy-MM-dd"),
                    dateFin = contrat.DateFinPrevue.ToString("yyyy-MM-dd"),
                    montant = montantAEnvoyer.ToString("0.00", CultureInfo.InvariantCulture)
                });
            }

            ViewData["IdAdherent"] = new SelectList(_context.Adherents.Select(a => new { a.IdAdherent, Nom = a.Nom + " " + a.Prenom }), "IdAdherent", "Nom", contrat.IdAdherent);
            ViewData["IdTypeAbonnement"] = new SelectList(_context.TypesAbonnements, "IdTypeAbonnement", "Libelle", contrat.IdTypeAbonnement);
            return View(contrat);
        }

        // ==========================================
        // EDIT (GET)
        // ==========================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contrat = await _context.Contrats.FindAsync(id);
            if (contrat == null) return NotFound();

            var listeAdherents = _context.Adherents
               .Select(a => new { IdAdherent = a.IdAdherent, NomComplet = a.Nom + " " + a.Prenom + " (Mat: " + a.Matricule + ")" })
               .ToList();

            ViewData["IdAdherent"] = new SelectList(listeAdherents, "IdAdherent", "NomComplet", contrat.IdAdherent);
            ViewData["IdTypeAbonnement"] = new SelectList(_context.TypesAbonnements, "IdTypeAbonnement", "Libelle", contrat.IdTypeAbonnement);

            return View(contrat);
        }

        // ==========================================
        // EDIT (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdContrat,IdAdherent,IdTypeAbonnement,DateDebut,DateFinPrevue,Montant,EstActif")] Contrat contrat)
        {
            if (id != contrat.IdContrat) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contrat);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContratExists(contrat.IdContrat)) return NotFound();
                    else throw;
                }
            }
            return View(contrat);
        }

        // ==========================================
        // DELETE (GET)
        // ==========================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var contrat = await _context.Contrats
                .Include(c => c.IdAdherentNavigation)
                .Include(c => c.IdTypeAbonnementNavigation)
                .FirstOrDefaultAsync(m => m.IdContrat == id);

            if (contrat == null) return NotFound();

            return View(contrat);
        }

        // ==========================================
        // DELETE (POST)
        // ==========================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contrat = await _context.Contrats.Include(c => c.Paiements).FirstOrDefaultAsync(m => m.IdContrat == id);

            if (contrat != null)
            {
                if (contrat.Paiements != null && contrat.Paiements.Any())
                    _context.Paiements.RemoveRange(contrat.Paiements);

                _context.Contrats.Remove(contrat);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ContratExists(int id)
        {
            return _context.Contrats.Any(e => e.IdContrat == id);
        }
    }
}