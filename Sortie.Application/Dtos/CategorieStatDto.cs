namespace Sortie.Application.Dtos
{
    public class CategorieStatDto
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public int NombreSorties { get; set; }
    }
}