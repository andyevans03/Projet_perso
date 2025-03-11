namespace Sortie.Application.Dtos
{
    public class UpdateUtilisateurDto
    {
        public int Id { get; set; }

        public string Nom { get; set; } = null!;

        public string Prenom { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string MotDePasse { get; set; } = null!;

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? GooglePlaceId { get; set; }

        public DateTime DateDeNaissance { get; set; }

        public DateTime? DateCreation { get; set; }

        public DateTime? DateMaj { get; set; }

        public string? ImageUrl { get; set; }

        public string Genre { get; set; } = null!;

        public string StatutUtilisateur { get; set; } = null!;

    }
}    