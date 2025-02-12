using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Common;



namespace Sortie.Domain.Entities
{
    public class UserDto : BaseEntity
    {


        public int id { get; set; }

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
