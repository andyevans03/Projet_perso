using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Common;

namespace Sortie.Domain.Models
{
    public partial class SignalementSortieDto : BaseDto
    {
        public int Id { get; set; }

        public string Raison { get; set; } = null!;

        public DateTime? DateSignalement { get; set; }

        public int IdSortie { get; set; }

        public int IdUtilisateur { get; set; }

        public string StatutSignalementSortie { get; set; } = null!;


    }
}
