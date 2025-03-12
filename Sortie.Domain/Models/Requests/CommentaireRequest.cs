using Sortie.Domain.Common;
// using Sortie.Infrastructure.Persistence.Entities;

namespace Sortie.Domain.Models
{
    public class CommentaireRequest : BaseDto
    {
        public string Contenu { get; set; } = null!;
        public int IdUtilisateur { get; set; }
        public int IdSortie { get; set; }
    }
}
