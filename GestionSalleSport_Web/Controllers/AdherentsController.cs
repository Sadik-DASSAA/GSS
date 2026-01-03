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
    public class AdherentsController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public AdherentsController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // GET: Adherents
        public async Task<IActionResult> Index()
        {
            // ✅ CORRECTION : On ajoute .Include(a => a.Contrats)
            // Cela permet de vérifier dans la vue si l'adhérent a payé ou non
            var listeAdherents = _context.Adherents
                .Include(a => a.Contrats) // Important !
                .ThenInclude(c => c.IdTypeAbonnementNavigation) // Pour afficher le nom de la formule si besoin
                .ToListAsync();

            return View(await listeAdherents);
        }
        
        // GET: Adherents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adherent = await _context.Adherents
                .FirstOrDefaultAsync(m => m.IdAdherent == id);
            if (adherent == null)
            {
                return NotFound();
            }

            return View(adherent);
        }

        // GET: Adherents/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Adherents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Adherents/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAdherent,Nom,Prenom,DateNaissance,Adresse,Telephone,Email")] Adherent adherent)
        {
            // 1. GÉNÉRATION AUTOMATIQUE DU MATRICULE
            // On crée un code unique (Ex: ADH-20231220-1430)
            adherent.Matricule = "ADH-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");

            // 2. DATE D'INSCRIPTION AUTOMATIQUE
            // Si la date n'est pas saisie (elle vaut MinValue), on met la date d'aujourd'hui
            if (adherent.DateInscription == DateTime.MinValue)
            {
                adherent.DateInscription = DateTime.Now;
            }

            // 3. SAUVEGARDE
            // On force la sauvegarde avec un try/catch pour éviter les blocages de validation sur le Matricule vide
            try
            {
                _context.Add(adherent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                // En cas d'erreur, on peut loguer l'erreur ici
            }

            return View(adherent);
        }
        
        // GET: Adherents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adherent = await _context.Adherents.FindAsync(id);
            if (adherent == null)
            {
                return NotFound();
            }
            return View(adherent);
        }

        // POST: Adherents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAdherent,Matricule,Nom,Prenom,DateNaissance,Sexe,Telephone,Email,PhotoPath,DateInscription")] Adherent adherent)
        {
            if (id != adherent.IdAdherent)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(adherent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdherentExists(adherent.IdAdherent))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(adherent);
        }

        // GET: Adherents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adherent = await _context.Adherents
                .FirstOrDefaultAsync(m => m.IdAdherent == id);
            if (adherent == null)
            {
                return NotFound();
            }

            return View(adherent);
        }

        // POST: Contrats/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contrat = await _context.Contrats.FindAsync(id);

            if (contrat != null)
            {
                // ÉTAPE 1 : Supprimer d'abord les paiements associés à ce contrat
                // Sinon SQL refuse la suppression (Reference Constraint)
                var paiementsLies = _context.Paiements.Where(p => p.IdContrat == id);
                _context.Paiements.RemoveRange(paiementsLies);

                // ÉTAPE 2 : Maintenant on peut supprimer le contrat
                _context.Contrats.Remove(contrat);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        private bool ContratExists(int id)
        {
            return _context.Contrats.Any(e => e.IdContrat == id);
        }
        private bool AdherentExists(int id)
        {
            return _context.Adherents.Any(e => e.IdAdherent == id);
        }
    }
}
