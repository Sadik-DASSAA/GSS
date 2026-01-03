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
    public class SeancesController : Controller
    {
        private readonly GestionSalleSportCompletContext _context;

        public SeancesController(GestionSalleSportCompletContext context)
        {
            _context = context;
        }

        // GET: Seances
        public async Task<IActionResult> Index()
        {
            var gestionSalleSportCompletContext = _context.Seances.Include(s => s.IdActiviteNavigation).Include(s => s.IdCoachNavigation);
            return View(await gestionSalleSportCompletContext.ToListAsync());
        }

        // GET: Seances/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seance = await _context.Seances
                .Include(s => s.IdActiviteNavigation)
                .Include(s => s.IdCoachNavigation)
                .FirstOrDefaultAsync(m => m.IdSeance == id);
            if (seance == null)
            {
                return NotFound();
            }

            return View(seance);
        }

        // GET: Seances/Create
        public IActionResult Create()
        {
            // 1. Pour les ACTIVITÉS (Afficher le Nom au lieu de l'ID)
            ViewData["IdActivite"] = new SelectList(_context.Activites, "IdActivite", "NomActivite");

            // 2. Pour les COACHS (Afficher le Nom au lieu de l'ID)
            ViewData["IdCoach"] = new SelectList(_context.Coachs, "IdCoach", "Nom");

            return View();
        }

        // POST: Seances/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSeance,JourSemaine,HeureDebut,HeureFin,IdCoach,IdActivite,Salle")] Seance seance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(seance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdActivite"] = new SelectList(_context.Activites, "IdActivite", "IdActivite", seance.IdActivite);
            ViewData["IdCoach"] = new SelectList(_context.Coachs, "IdCoach", "IdCoach", seance.IdCoach);
            return View(seance);
        }

        // GET: Seances/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seance = await _context.Seances.FindAsync(id);
            if (seance == null)
            {
                return NotFound();
            }
            ViewData["IdActivite"] = new SelectList(_context.Activites, "IdActivite", "IdActivite", seance.IdActivite);
            ViewData["IdCoach"] = new SelectList(_context.Coachs, "IdCoach", "IdCoach", seance.IdCoach);
            return View(seance);
        }

        // POST: Seances/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdSeance,JourSemaine,HeureDebut,HeureFin,IdCoach,IdActivite,Salle")] Seance seance)
        {
            if (id != seance.IdSeance)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(seance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SeanceExists(seance.IdSeance))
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
            ViewData["IdActivite"] = new SelectList(_context.Activites, "IdActivite", "IdActivite", seance.IdActivite);
            ViewData["IdCoach"] = new SelectList(_context.Coachs, "IdCoach", "IdCoach", seance.IdCoach);
            return View(seance);
        }

        // GET: Seances/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seance = await _context.Seances
                .Include(s => s.IdActiviteNavigation)
                .Include(s => s.IdCoachNavigation)
                .FirstOrDefaultAsync(m => m.IdSeance == id);
            if (seance == null)
            {
                return NotFound();
            }

            return View(seance);
        }

        // POST: Seances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var seance = await _context.Seances.FindAsync(id);
            if (seance != null)
            {
                _context.Seances.Remove(seance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SeanceExists(int id)
        {
            return _context.Seances.Any(e => e.IdSeance == id);
        }
    }
}
