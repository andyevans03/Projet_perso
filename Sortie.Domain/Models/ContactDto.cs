using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Common;

namespace Sortie.Domain.Models
{
    public partial class ContactDTO : BaseDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public string AdresseMail { get; set; } = null!;
        public string Telephone { get; set; } = null!;
        public string Message { get; set; } = null!;
        public DateTime? DateCreation { get; set; }
    }
}
