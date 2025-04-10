using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Common;
using Sortie.Domain.Enums;

namespace Sortie.Domain.Models
{
    public partial class SignalementSortieDto : BaseDto
    {
        public int Id { get; set; }

        public string Raison { get; set; } = null!;

        public DateTime? DateSignalement { get; set; }

        public int IdSortie { get; set; }

        public int IdUtilisateur { get; set; }

public string StatutSignalementSortie { get; set; } = StatutSignalementSortieEnum.EnAttente.ToFriendlyString();
        //public virtual SortieDto Sortie { get; set; } = null!;
        //public virtual UtilisateurDto Utilisateur { get; set; } = null!;
        public string? TitreSortie { get; set; }
        public string? DescritpionSortie { get; set; }
        public DateTime? DateCreationSortie { get; set; }
        public string? LieuSortie { get; set; }
        public string? StatutSortie { get; set; }
        public string? NomUtilisateur { get; set; }
       



    }
}
