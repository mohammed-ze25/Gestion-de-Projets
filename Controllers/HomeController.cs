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

                public async Task<IActionResult> Statistiques()
        {
            var viewModel = new StatistiquesViewModel
            {
                // Projets par statut
                NombreProjetsParStatut = await _context.Projets
                    .GroupBy(p => p.Statut)
                    .Select(g => new StatParStatut 
                    { 
                        Statut = g.Key.ToString(), 
                        Nombre = g.Count() 
                    })
                    .ToListAsync(),
                    
                // Tâches par priorité
                NombreTachesParPriorite = await _context.Taches
                    .GroupBy(t => t.Priorite)
                    .Select(g => new StatParPriorite
                    {
                        Priorite = g.Key.ToString(),
                        Nombre = g.Count()
                    })
                    .ToListAsync(),
                    
                // Top 5 membres les plus productifs
                Top5MembresProductifs = await _context.Membres
                    .Where(m => m.EstActif)
                    .Select(m => new MembreProductivite
                    {
                        Membre = m,
                        NombreTachesTerminees = m.TachesAssignees.Count(t => t.EstTerminee),
                        NombreTachesTotales = m.TachesAssignees.Count,
                        TauxCompletion = m.TachesAssignees.Any() 
                            ? (double)m.TachesAssignees.Count(t => t.EstTerminee) / m.TachesAssignees.Count * 100 
                            : 0
                    })
                    .OrderByDescending(m => m.NombreTachesTerminees)
                    .Take(5)
                    .ToListAsync(),
                    
                // Projets en retard
                ProjetsEnRetard = await _context.Projets
                    .Include(p => p.ChefProjet)
                    .Where(p => p.DateFinPrevue.HasValue 
                        && p.DateFinPrevue.Value < DateTime.Now 
                        && p.Statut != StatutProjet.Termine)
                    .OrderBy(p => p.DateFinPrevue)
                    .ToListAsync(),
                    
                // Budget total et moyen
                BudgetTotal = await _context.Projets
                    .Where(p => p.Budget.HasValue)
                    .SumAsync(p => p.Budget.Value),
                    
                BudgetMoyen = await _context.Projets
                    .Where(p => p.Budget.HasValue)
                    .AverageAsync(p => p.Budget.Value),
                    
                // Tâches terminées par mois (6 derniers mois)
                TachesTermineesParMois = Enumerable.Range(0, 6)
                    .Select(i => DateTime.Now.AddMonths(-i))
                    .Select(date => new TachesParMois
                    {
                        Mois = date.ToString("MMMM yyyy"),
                        Nombre = _context.Taches.Count(t => 
                            t.EstTerminee 
                            && t.DateCreation.Year == date.Year 
                            && t.DateCreation.Month == date.Month)
                    })
                    .OrderBy(t => t.Mois)
                    .ToList()
            };
            
            return View(viewModel);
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