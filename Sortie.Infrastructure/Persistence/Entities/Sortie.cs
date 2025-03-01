using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class Sortie
{
    public int Id { get; set; }

    public string Titre { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime DateSortie { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public string? GooglePlaceId { get; set; }

    public string Lieu { get; set; } = null!;

    public int NbrParticipant { get; set; }

    public int MaxParticipant { get; set; }

    public DateTime? DateMaj { get; set; }

    public DateTime? DateCreation { get; set; }

    public string? ImageUrl { get; set; }

    public string? Image1 { get; set; }

    public string? Image2 { get; set; }

    public string? Image3 { get; set; }

    public string? Image4 { get; set; }

    public string? Image5 { get; set; }

    public bool Actif { get; set; }

    public double? Prix { get; set; }

    public string Statut { get; set; } = null!;

    public string StatutSortie { get; set; } = null!;

    public int IdUtilisateur { get; set; }

    [JsonIgnore]
    public virtual ICollection<Commentaire> Commentaires { get; set; } = new List<Commentaire>();
    [JsonIgnore]
    public virtual Utilisateur IdUtilisateurNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<NoterSortie> NoterSorties { get; set; } = new List<NoterSortie>();
    [JsonIgnore]
    public virtual ICollection<Participation> Participations { get; set; } = new List<Participation>();
    [JsonIgnore]
    public virtual ICollection<SignalementSortie> SignalementSorties { get; set; } = new List<SignalementSortie>();
    [JsonIgnore]
    public virtual ICollection<SortieFavorite> SortieFavorites { get; set; } = new List<SortieFavorite>();
    [JsonIgnore]
    public virtual ICollection<Categorie> Categories { get; set; } = new List<Categorie>();
    [JsonIgnore]
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
}
