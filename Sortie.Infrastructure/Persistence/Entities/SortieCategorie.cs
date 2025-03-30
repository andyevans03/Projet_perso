using System.Text.Json.Serialization;

namespace Sortie.Infrastructure.Persistence.Entities
{
    public class SortieCategorie
    {
        public int idCategorie { get; set; }
        public int idSortie { get; set; }

        [JsonIgnore]
        public virtual Categorie Categorie { get; set; }
        [JsonIgnore]
        public virtual Sortie Sortie { get; set; }
    }
}