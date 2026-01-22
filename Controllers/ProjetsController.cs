using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionProjets.Data;
using GestionProjets.Models;
using GestionProjets.Models.Enums;

namespace GestionProjets.Controllers
{
    public class ProjetsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProjetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Projets
        public async Task<IActionResult> Index(string searchString, StatutProjet? statut, string sortOrder)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentStatut"] = statut;
            ViewData["NomSortParm"] = String.IsNullOrEmpty(sortOrder) ? "nom_desc" : "";
            ViewData["DateSortParm"] = sortOrder == "Date" ? "date_desc" : "Date";

            var projets = _context.Projets
                .Include(p => p.ChefProjet)
                .Include(p => p.Taches)
                .AsQueryable();

            // Filtrage par recherche
            if (!String.IsNullOrEmpty(searchString))
            {
                projets = projets.Where(p => p.Nom.Contains(searchString));
            }

            // Filtrage par statut
            if (statut.HasValue)
            {
                projets = projets.Where(p => p.Statut == statut.Value);
            }

            // Tri
            projets = sortOrder switch
            {
                "nom_desc" => projets.OrderByDescending(p => p.Nom),
                "Date" => projets.OrderBy(p => p.DateDebut),
                "date_desc" => projets.OrderByDescending(p => p.DateDebut),
                _ => projets.OrderBy(p => p.Nom),
            };

            return View(await projets.ToListAsync());
        }

        // GET: Projets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets
                .Include(p => p.ChefProjet)
                .Include(p => p.Taches)
                    .ThenInclude(t => t.Membre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }

        // GET: Projets/Create
        public IActionResult Create()
        {
            ViewData["ChefProjetId"] = new SelectList(
                _context.Membres.Where(m => m.EstActif), 
                "Id", 
                "NomComplet"
            );
            return View();
        }

        // POST: Projets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Description,DateDebut,DateFinPrevue,Budget,ChefProjetId,Statut")] Projet projet)
        {
            if (ModelState.IsValid)
            {
                // Validation personnalisée
                if (projet.DateFinPrevue.HasValue && projet.DateFinPrevue.Value < projet.DateDebut)
                {
                    ModelState.AddModelError("DateFinPrevue", "La date de fin doit être après la date de début");
                }
                else
                {
                    projet.DateCreation = DateTime.Now;
                    _context.Add(projet);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Projet créé avec succès!";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["ChefProjetId"] = new SelectList(
                _context.Membres.Where(m => m.EstActif), 
                "Id", 
                "NomComplet", 
                projet.ChefProjetId
            );
            return View(projet);
        }

        // GET: Projets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets.FindAsync(id);
            if (projet == null)
            {
                return NotFound();
            }

            ViewData["ChefProjetId"] = new SelectList(
                _context.Membres.Where(m => m.EstActif), 
                "Id", 
                "NomComplet", 
                projet.ChefProjetId
            );
            return View(projet);
        }

        // POST: Projets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description,DateDebut,DateFinPrevue,Budget,ChefProjetId,Statut,DateCreation")] Projet projet)
        {
            if (id != projet.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(projet);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Projet modifié avec succès!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProjetExists(projet.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewData["ChefProjetId"] = new SelectList(
                _context.Membres.Where(m => m.EstActif), 
                "Id", 
                "NomComplet", 
                projet.ChefProjetId
            );
            return View(projet);
        }

        // GET: Projets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets
                .Include(p => p.ChefProjet)
                .Include(p => p.Taches)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }

        // POST: Projets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projet = await _context.Projets.FindAsync(id);
            if (projet != null)
            {
                _context.Projets.Remove(projet);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Projet supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProjetExists(int id)
        {
            return _context.Projets.Any(e => e.Id == id);
        }
    }
}