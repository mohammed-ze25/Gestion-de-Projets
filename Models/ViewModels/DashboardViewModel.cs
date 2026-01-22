namespace GestionProjets.Models
{
    public class DashboardViewModel
    {
        public int NombreTotalProjets { get; set; }
        public int NombreProjetsActifs { get; set; }
        public int NombreProjetsTermines { get; set; }
        public int NombreProjetsEnRetard { get; set; }
        public int NombreTotalTaches { get; set; }
        public List<Projet> DerniersProjets { get; set; } = new();
        public List<Tache> TachesUrgentes { get; set; } = new();
        public List<MembreEquipe> MembresActifs { get; set; } = new();
    }
}