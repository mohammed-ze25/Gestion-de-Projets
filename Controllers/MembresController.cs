using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionProjets.Data;
using GestionProjets.Models;

namespace GestionProjets.Controllers
{
    public class MembresController : Controller
    {
        private readonly ApplicationDbContext _context;
    
       public MembresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Membres
        public async Task<IActionResult> Index(string searchString, bool? actifsUniquement)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["ActifsUniquement"] = actifsUniquement ?? true;

            var membres = _context.Membres.AsQueryable();

            // Filtrage par recherche
            if (!String.IsNullOrEmpty(searchString))
            {
                membres = membres.Where(m => 
                    m.Nom.Contains(searchString) || 
                    m.Prenom.Contains(searchString) ||
                    m.Email.Contains(searchString));
            }

            // Filtrage actifs uniquement
            if (actifsUniquement ?? true)
            {
                membres = membres.Where(m => m.EstActif);
            }

            var listeMembres = await membres
                .Include(m => m.TachesAssignees)
                .Include(m => m.ProjetsGeres)
                .OrderBy(m => m.Nom)
                .ThenBy(m => m.Prenom)
                .ToListAsync();

            return View(listeMembres);
        }

        // GET: Membres/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var membre = await _context.Membres
                .Include(m => m.ProjetsGeres)
                .Include(m => m.TachesAssignees)
                    .ThenInclude(t => t.Projet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (membre == null)
            {
                return NotFound();
            }

            return View(membre);
        }

        // GET: Membres/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Membres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Prenom,Email,Poste,PhotoUrl,DateEmbauche,EstActif")] MembreEquipe membre)
        {
            if (ModelState.IsValid)
            {
                // Vérifier si l'email existe déjà
                if (await _context.Membres.AnyAsync(m => m.Email == membre.Email))
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé");
                    return View(membre);
                }

                _context.Add(membre);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Membre ajouté avec succès!";
                return RedirectToAction(nameof(Index));
            }
            return View(membre);
        }

        // GET: Membres/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var membre = await _context.Membres.FindAsync(id);
            if (membre == null)
            {
                return NotFound();
            }
            return View(membre);
        }

        // POST: Membres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Email,Poste,PhotoUrl,DateEmbauche,EstActif")] MembreEquipe membre)
        {
            if (id != membre.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Vérifier si l'email existe déjà pour un autre membre
                if (await _context.Membres.AnyAsync(m => m.Email == membre.Email && m.Id != membre.Id))
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé");
                    return View(membre);
                }

                try
                {
                    _context.Update(membre);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Membre modifié avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MembreExists(membre.Id))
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
            return View(membre);
        }

        // POST: Membres/ToggleActif
        [HttpPost]
        public async Task<IActionResult> ToggleActif(int id)
        {
            var membre = await _context.Membres.FindAsync(id);
            if (membre == null)
            {
                return NotFound();
            }

            membre.EstActif = !membre.EstActif;
            await _context.SaveChangesAsync();

            return Json(new { success = true, estActif = membre.EstActif });
        }

        private bool MembreExists(int id)
        {
            return _context.Membres.Any(e => e.Id == id);
        }
    }
}
        