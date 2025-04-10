using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class Utilisateur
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

    public DateTime? DateEmbauche { get; set; }

    public bool EstSupprime { get; set; }

    public string? AdressePostale { get; set; }

    public string? Telephone { get; set; }

    public string? CP { get; set; }

    public string? Role { get; set; }

    public virtual ICollection<Commentaire> Commentaires { get; set; } = new List<Commentaire>();

    public virtual ICollection<NoterSortie> NoterSorties { get; set; } = new List<NoterSortie>();

    public virtual ICollection<Participation> Participations { get; set; } = new List<Participation>();

    public virtual ICollection<SignalementCommentaire> SignalementCommentaires { get; set; } = new List<SignalementCommentaire>();

    public virtual ICollection<SignalementSortie> SignalementSorties { get; set; } = new List<SignalementSortie>();

    public virtual ICollection<SortieFavorite> SortieFavorites { get; set; } = new List<SortieFavorite>();

    public virtual ICollection<Sortie> Sorties { get; set; } = new List<Sortie>();

    public virtual ICollection<Interest> Interests { get; set; } = new List<Interest>();
}
