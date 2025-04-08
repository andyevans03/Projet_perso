namespace Sortie.Application.Dtos
{
    public class CreationUtilisateurGoogleDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        public string Prenom { get; set; }

        public string Email { get; set; }

 
        public string? ImageUrl { get; set; }
    }
}