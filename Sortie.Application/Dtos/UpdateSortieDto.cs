namespace Sortie.Application.Dtos
{
    public class UpdateSortieDto
    {
        public string Titre { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime DateSortie { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? GooglePlaceId { get; set; }

        public string Lieu { get; set; } = null!;

        public int NbrParticipant { get; set; }

        public int MaxParticipant { get; set; }

        public DateTime? DateMaj { get; set; }

        public DateTime? DateCreation { get; set; }

        public string? ImageUrl { get; set; }

        public string? Image1 { get; set; }

        public string? Image2 { get; set; }

        public string? Image3 { get; set; }

        public string? Image4 { get; set; }

        public string? Image5 { get; set; }

        public bool Actif { get; set; }

        public double? Prix { get; set; }

        public string Statut { get; set; } = null!;

        public string StatutSortie { get; set; }
    }
}