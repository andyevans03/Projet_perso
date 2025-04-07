﻿using Sortie.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Sortie.Infrastructure.Persistence.Entities;
using Sortie.Domain.Common;
using Sortie.Domain.Enums;
// using Sortie.Infrastructure.Persistence.Entities;



namespace Sortie.Domain.Models
{
    public class UtilisateurDto : BaseDto
    {
        public int Id { get; set; }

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
        public string? Role { get; set; }

        public DateTime? DateEmbauche { get; set; }

        public string? AdressePostale { get; set; }

        public string? Telephone { get; set; }

        public string? CP { get; set; }

        public virtual ICollection<CommentaireDto> Commentaires { get; set; } = new List<CommentaireDto>();

        public virtual ICollection<NoterSortieDto> Notations { get; set; } = new List<NoterSortieDto>();

        public virtual ICollection<int> Participations { get; set; } = new List<int>();

        public virtual ICollection<SignalementCommentaireDto> SignalementCommentaires { get; set; } = new List<SignalementCommentaireDto>();

        public virtual ICollection<SignalementSortieDto> SignalementSorties { get; set; } = new List<SignalementSortieDto>();

        public virtual ICollection<SortieFavoriteDto> SortieFavorites { get; set; } = new List<SortieFavoriteDto>();

    }
}
