using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionProjets.Data;
using GestionProjets.Models;
using GestionProjets.Models.Enums;

namespace GestionProjets.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel
            {
                NombreTotalProjets = await _context.Projets.CountAsync(),
                NombreProjetsActifs = await _context.Projets
                    .CountAsync(p => p.Statut == StatutProjet.EnCours),
                NombreProjetsTermines = await _context.Projets
                    .CountAsync(p => p.Statut == StatutProjet.Termine),
                NombreProjetsEnRetard = await _context.Projets
                    .CountAsync(p => p.DateFinPrevue.HasValue 
                        && p.DateFinPrevue.Value < DateTime.Now 
                        && p.Statut != StatutProjet.Termine),
                NombreTotalTaches = await _context.Taches.CountAsync(),
                DerniersProjets = await _context.Projets
                    .Include(p => p.ChefProjet)
                    .OrderByDescending(p => p.DateCreation)
                    .Take(5)
                    .ToListAsync(),
                TachesUrgentes = await _context.Taches
                    .Include(t => t.Projet)
                    .Include(t => t.Membre)
                    .Where(t => !t.EstTerminee 
                        && t.DateEcheance.HasValue 
                        && t.DateEcheance.Value <= DateTime.Now.AddDays(3))
                    .OrderBy(t => t.DateEcheance)
                    .Take(10)
                    .ToListAsync(),
                MembresActifs = await _context.Membres
                    .Where(m => m.EstActif)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}