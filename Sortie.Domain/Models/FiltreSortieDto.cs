using Sortie.Domain.Common;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Domain.Models
{
    public class FiltreSortie
    {
        public string? Nom { get; set; }
         
        public string? Lieu { get; set; }

        public int? PrixMinimum { get; set; }

        public int? PrixMaximum { get; set; }
        public int? NbrParticipant { get; set; }

        public DateTime? Date { get; set; }

        public virtual ICollection<int>? IdCategories { get; set; } = new List<int>();
        public virtual ICollection<int>? IdTags { get; set; } = new List<int>();

    }
}
