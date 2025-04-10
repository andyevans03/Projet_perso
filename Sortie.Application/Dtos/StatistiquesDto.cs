using Sortie.Domain.Models;

namespace Sortie.API.Models
{
    public class StatistiquesDto
    {
        public int TotalSorties { get; set; }
        public int TotalModerateurs { get; set; }
        public int TotalUtilisateurs { get; set; }

        public int totalParticipants { get; set; }
        public List<UtilisateurDto> Utilisateurs { get; set; }

        public int TotalSortiesPayantes { get; set; }
        public int TotalSortiesGratuites { get; set; }
    }
}
