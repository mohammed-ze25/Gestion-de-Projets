namespace GestionProjets.Models
{
    public class StatistiquesViewModel
    {
        public List<StatParStatut> NombreProjetsParStatut { get; set; } = new();
        public List<StatParPriorite> NombreTachesParPriorite { get; set; } = new();
        public List<MembreProductivite> Top5MembresProductifs { get; set; } = new();
        public List<Projet> ProjetsEnRetard { get; set; } = new();
        public List<TachesParMois> TachesTermineesParMois { get; set; } = new();
        public decimal BudgetTotal { get; set; }
        public decimal BudgetMoyen { get; set; }
    }
    
    public class StatParStatut
    {
        public string Statut { get; set; } = string.Empty;
        public int Nombre { get; set; }
    }
    
    public class StatParPriorite
    {
        public string Priorite { get; set; } = string.Empty;
        public int Nombre { get; set; }
    }
    
    public class MembreProductivite
    {
        public MembreEquipe Membre { get; set; } = null!;
        public int NombreTachesTerminees { get; set; }
        public int NombreTachesTotales { get; set; }
        public double TauxCompletion { get; set; }
    }
    
    public class TachesParMois
    {
        public string Mois { get; set; } = string.Empty;
        public int Nombre { get; set; }
    }
}