using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class Categorie
{
    public int Id { get; set; }

    public string Titre { get; set; } = null!;

    public string? Image { get; set; }

    public virtual ICollection<Sortie> IdSorties { get; set; } = new List<Sortie>();
}
