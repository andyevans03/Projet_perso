namespace Sortie.Application.Dtos
{
    public class UpdateSortieDto
    {
        
        public int Id { get; set; }
        public string Titre { get; set; }

        public string? Description { get; set; }

        public DateTime DateSortie { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? GooglePlaceId { get; set; }

        public string Lieu { get; set; }

        public int MaxParticipant { get; set; }

        public DateTime? DateMaj { get; set; }


        public string? ImageUrl { get; set; }

        public string? Image1 { get; set; }

        public string? Image2 { get; set; }

        public string? Image3 { get; set; }

        public string? Image4 { get; set; }

        public string? Image5 { get; set; }

        public bool Actif { get; set; }

        public double? Prix { get; set; }

        public int IdUtilisateurDto { get; set; }

        public string StatutSortie { get; set; }

        public List<int> CategoryIds { get; set; } = new List<int>();

    }
}