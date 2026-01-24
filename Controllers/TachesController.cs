using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionProjets.Data;
using GestionProjets.Models;
using GestionProjets.Models.Enums;

namespace GestionProjets.Controllers
{
    public class TachesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TachesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Taches
        public async Task<IActionResult> Index(string searchString, int? projetId, int? membreId, StatutTache? statut, bool? enRetard)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", projetId);
            ViewData["MembreId"] = new SelectList(_context.Membres.Where(m => m.EstActif), "Id", "NomComplet", membreId);

            var taches = _context.Taches
                .Include(t => t.Projet)
                .Include(t => t.Membre)
                .AsQueryable();

            // Filtres
            if (!String.IsNullOrEmpty(searchString))
            {
                taches = taches.Where(t => t.Titre.Contains(searchString));
            }

            if (projetId.HasValue)
            {
                taches = taches.Where(t => t.ProjetId == projetId.Value);
            }

            if (membreId.HasValue)
            {
                taches = taches.Where(t => t.MembreId == membreId.Value);
            }

            if (statut.HasValue)
            {
                taches = taches.Where(t => t.Statut == statut.Value);
            }

            if (enRetard.HasValue && enRetard.Value)
            {
                taches = taches.Where(t => t.DateEcheance.HasValue 
                    && t.DateEcheance.Value < DateTime.Now 
                    && !t.EstTerminee);
            }

            return View(await taches.OrderBy(t => t.DateEcheance).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tache = await _context.Taches
                .Include(t => t.Projet)
                .Include(t => t.Membre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (tache == null)
            {
                return NotFound();
            }

            return View(tache);
        }

        // GET: Taches/Create
        public IActionResult Create(int? projetId)
        {
            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", projetId);
            ViewData["MembreId"] = new SelectList(_context.Membres.Where(m => m.EstActif), "Id", "NomComplet");
            
            var tache = new Tache();
            if (projetId.HasValue)
            {
                tache.ProjetId = projetId.Value;
            }

            return View(tache);
        }

        // POST: Taches/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Titre,Description,ProjetId,MembreId,DateEcheance,Priorite,Statut")] Tache tache)
        {
            if (ModelState.IsValid)
            {
                tache.DateCreation = DateTime.Now;
                _context.Add(tache);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Tâche créée avec succès!";
                return RedirectToAction("Details", "Projets", new { id = tache.ProjetId });
            }

            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", tache.ProjetId);
            ViewData["MembreId"] = new SelectList(_context.Membres.Where(m => m.EstActif), "Id", "NomComplet", tache.MembreId);
            return View(tache);
        }

        // GET: Taches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tache = await _context.Taches
                .Include(t => t.Projet)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tache == null)
            {
                return NotFound();
            }

            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", tache.ProjetId);
            ViewData["MembreId"] = new SelectList(_context.Membres.Where(m => m.EstActif), "Id", "NomComplet", tache.MembreId);
            return View(tache);
        }

        // POST: Taches/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Description,ProjetId,MembreId,DateEcheance,Priorite,Statut,EstTerminee,DateCreation")] Tache tache)
        {
            if (id != tache.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Synchroniser EstTerminee avec Statut
                    if (tache.EstTerminee && tache.Statut != StatutTache.Terminee)
                    {
                        tache.Statut = StatutTache.Terminee;
                    }
                    else if (!tache.EstTerminee && tache.Statut == StatutTache.Terminee)
                    {
                        tache.Statut = StatutTache.EnCours;
                    }

                    _context.Update(tache);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Tâche modifiée avec succès!";
                    return RedirectToAction(nameof(Details), new { id = tache.Id });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TacheExists(tache.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["ProjetId"] = new SelectList(_context.Projets, "Id", "Nom", tache.ProjetId);
            ViewData["MembreId"] = new SelectList(_context.Membres.Where(m => m.EstActif), "Id", "NomComplet", tache.MembreId);
            return View(tache);
        }

        // GET: Taches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tache = await _context.Taches
                .Include(t => t.Projet)
                .Include(t => t.Membre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (tache == null)
            {
                return NotFound();
            }

            return View(tache);
        }

        // POST: Taches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tache = await _context.Taches.FindAsync(id);
            if (tache != null)
            {
                var projetId = tache.ProjetId;
                _context.Taches.Remove(tache);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Tâche supprimée avec succès!";
                return RedirectToAction("Details", "Projets", new { id = projetId });
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Taches/ToggleTerminee/5
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ToggleTerminee(int id, string returnUrl = null)
{
    var tache = await _context.Taches.FindAsync(id);
    if (tache == null)
    {
        return NotFound();
    }

    tache.EstTerminee = !tache.EstTerminee;
    tache.Statut = tache.EstTerminee ? StatutTache.Terminee : StatutTache.EnCours;
    
    await _context.SaveChangesAsync();
    
    TempData["Success"] = tache.EstTerminee 
        ? "Tâche marquée comme terminée !" 
        : "Tâche marquée comme non terminée !";

    // Si returnUrl est fourni, rediriger vers cette URL
    if (!string.IsNullOrEmpty(returnUrl))
    {
        return Redirect(returnUrl);
    }

    // Sinon, rediriger vers Details
    return RedirectToAction(nameof(Details), new { id = id });
}

    // POST: Taches/ToggleTermineeAjax/5 (pour les appels AJAX)
    [HttpPost]
    public async Task<IActionResult> ToggleTermineeAjax(int id)
    {
        var tache = await _context.Taches.FindAsync(id);
        if (tache == null)
        {
            return NotFound();
        }

        tache.EstTerminee = !tache.EstTerminee;
        tache.Statut = tache.EstTerminee ? StatutTache.Terminee : StatutTache.EnCours;
        
        await _context.SaveChangesAsync();

        return Json(new { success = true, estTerminee = tache.EstTerminee });
    }

        private bool TacheExists(int id)
        {
            return _context.Taches.Any(e => e.Id == id);
        }
    }
}