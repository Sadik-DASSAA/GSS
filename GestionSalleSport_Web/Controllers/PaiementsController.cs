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
    public class PaiementsController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public PaiementsController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // GET: Paiements
        public async Task<IActionResult> Index()
        {
            var paiements = _context.Paiements
                .Include(p => p.IdContratNavigation)
                .ThenInclude(c => c.IdAdherentNavigation)
                .OrderByDescending(p => p.DatePaiement);
            return View(await paiements.ToListAsync());
        }

        // GET: Paiements/Create
        public IActionResult Create(int idAdherent, int idTypeAbo, DateTime dateDeb, DateTime dateFin, string montant)
        {
            decimal montantAuto = 0;
            // On essaie de lire le montant, mais le POST ne lui fera pas confiance de toute façon
            if (!string.IsNullOrEmpty(montant))
            {
                decimal.TryParse(montant.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out montantAuto);
            }

            var paiement = new Paiement
            {
                Montant = montantAuto,
                DatePaiement = DateTime.Now
            };

            ViewBag.IdAdherent = idAdherent;
            ViewBag.IdTypeAbo = idTypeAbo;
            ViewBag.DateDeb = dateDeb;
            ViewBag.DateFin = dateFin;

            var adherent = _context.Adherents.Find(idAdherent);
            ViewBag.NomAdherent = adherent?.Nom + " " + adherent?.Prenom;

            return View(paiement);
        }

        // ✅ POST: Create (VERSION SÉCURISÉE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MoyenPaiement,DatePaiement")] Paiement paiement, int idAdherent, int idTypeAbo, DateTime dateDeb, DateTime dateFin)
        {
            // 1. RÉCUPÉRATION SÉCURISÉE DU PRIX
            // On ignore le montant du formulaire et on va chercher le vrai prix en base
            var typeAbonnement = await _context.TypesAbonnements.FindAsync(idTypeAbo);
            decimal montantReel = typeAbonnement != null ? typeAbonnement.PrixMensuel : 0;

            // On force le montant correct dans l'objet paiement
            paiement.Montant = montantReel;

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // 2. Création du contrat avec le montant réel
                    var contrat = new Contrat
                    {
                        IdAdherent = idAdherent,
                        IdTypeAbonnement = idTypeAbo,
                        DateDebut = dateDeb,
                        DateFinPrevue = dateFin,
                        Montant = montantReel, // Pas d'erreur possible ici
                        EstActif = true
                    };
                    _context.Contrats.Add(contrat);
                    await _context.SaveChangesAsync();

                    // 3. Enregistrement du paiement
                    paiement.IdContrat = contrat.IdContrat;
                    _context.Paiements.Add(paiement);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                    return RedirectToAction("Recu", "Contrats", new { id = contrat.IdContrat });
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();

                    // En cas d'erreur, on recharge les données pour la vue
                    var adherent = _context.Adherents.Find(idAdherent);
                    ViewBag.NomAdherent = adherent?.Nom + " " + adherent?.Prenom;
                    ViewBag.IdAdherent = idAdherent;
                    ViewBag.IdTypeAbo = idTypeAbo;
                    ViewBag.DateDeb = dateDeb;
                    ViewBag.DateFin = dateFin;
                    return View(paiement);
                }
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement == null) return NotFound();

            var listeContrats = _context.Contrats.Include(c => c.IdAdherentNavigation)
               .Select(c => new { IdContrat = c.IdContrat, Info = c.IdAdherentNavigation.Nom + " " + c.IdAdherentNavigation.Prenom })
               .ToList();

            ViewData["IdContrat"] = new SelectList(listeContrats, "IdContrat", "Info", paiement.IdContrat);
            return View(paiement);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPaiement,IdContrat,Montant,DatePaiement,MoyenPaiement")] Paiement paiement)
        {
            if (id != paiement.IdPaiement) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paiement);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaiementExists(paiement.IdPaiement)) return NotFound();
                    else throw;
                }
            }
            return View(paiement);
        }

        private bool PaiementExists(int id)
        {
            return _context.Paiements.Any(e => e.IdPaiement == id);
        }
    }
}