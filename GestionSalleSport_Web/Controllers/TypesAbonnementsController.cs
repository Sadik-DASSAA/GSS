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
    public class TypesAbonnementsController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public TypesAbonnementsController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. LISTE DES TYPES D'ABONNEMENT
        // ==========================================
        public async Task<IActionResult> Index()
        {
            // Vérification du rôle (Optionnel selon votre config)
            // string role = HttpContext.Session.GetString("UserRole");
            // if (role != "Admin") return RedirectToAction("Login", "Account");

            return View(await _context.TypesAbonnements.ToListAsync());
        }

        // ==========================================
        // ✅ 2. DÉTAILS (Celle qui manquait pour l'erreur 404)
        // ==========================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var typesAbonnement = await _context.TypesAbonnements
                .FirstOrDefaultAsync(m => m.IdTypeAbonnement == id);

            if (typesAbonnement == null) return NotFound();

            return View(typesAbonnement);
        }

        // ==========================================
        // 3. CRÉATION
        // ==========================================
        public IActionResult Create()
        {
            // if (HttpContext.Session.GetString("UserRole") != "Admin")
            //    return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdTypeAbonnement,Libelle,PrixMensuel,NbMoisEngagement,DureeMois,Description")] TypesAbonnement typesAbonnement)
        {
            if (ModelState.IsValid)
            {
                _context.Add(typesAbonnement);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Type d'abonnement créé avec succès !";
                return RedirectToAction(nameof(Index));
            }
            return View(typesAbonnement);
        }

        // ==========================================
        // 4. ÉDITION
        // ==========================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var typesAbonnement = await _context.TypesAbonnements.FindAsync(id);
            if (typesAbonnement == null) return NotFound();

            return View(typesAbonnement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdTypeAbonnement,Libelle,PrixMensuel,NbMoisEngagement,DureeMois,Description")] TypesAbonnement typesAbonnement)
        {
            if (id != typesAbonnement.IdTypeAbonnement) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(typesAbonnement);
                    await _context.SaveChangesAsync();
                    TempData["Succes"] = "Modifications enregistrées.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TypesAbonnementExists(typesAbonnement.IdTypeAbonnement)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(typesAbonnement);
        }

        // ==========================================
        // 5. SUPPRESSION
        // ==========================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var typesAbonnement = await _context.TypesAbonnements
                .FirstOrDefaultAsync(m => m.IdTypeAbonnement == id);

            if (typesAbonnement == null) return NotFound();

            return View(typesAbonnement);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var typesAbonnement = await _context.TypesAbonnements.FindAsync(id);
            if (typesAbonnement != null)
            {
                _context.TypesAbonnements.Remove(typesAbonnement);
                await _context.SaveChangesAsync();
                TempData["Succes"] = "Type d'abonnement supprimé.";
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================================================
        // ✅ API JSON : Utilisée par le contrat pour récupérer le prix
        // =========================================================================
        [HttpGet]
        public async Task<JsonResult> GetDetails(int id)
        {
            var type = await _context.TypesAbonnements.FindAsync(id);
            if (type == null) return Json(null);

            return Json(new
            {
                prixMensuel = type.PrixMensuel,
                nbMois = type.NbMoisEngagement,
                duree = type.DureeMois, // Ajout de la durée pour le calcul de date fin
                totalAffiche = type.PrixMensuel // Ou type.Prix si vous avez une logique spéciale
            });
        }

        private bool TypesAbonnementExists(int id)
        {
            return _context.TypesAbonnements.Any(e => e.IdTypeAbonnement == id);
        }
    }
}