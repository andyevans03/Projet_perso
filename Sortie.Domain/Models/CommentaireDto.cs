using Sortie.Domain.Common;
// using Sortie.Infrastructure.Persistence.Entities;

namespace Sortie.Domain.Models
{
    public class CommentaireDto : BaseDto
    {
        public int Id { get; set; }

        public string Contenu { get; set; } = null!;

        public DateTime? DateCreation { get; set; }

        public int IdUtilisateur { get; set; }

        public int IdSortie { get; set; }

        public string? NomUtilisateur { get; set; }

        public string? NomSortie { get; set; }

        public int NombreSignalements { get; set; }

        public string StatutCommentaire { get; set; } = null!;

        public virtual ICollection<SignalementCommentaireDto> SignalementCommentaires { get; set; } = new List<SignalementCommentaireDto>();
    }
}
