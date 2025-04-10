using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class Interest
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Utilisateur> Users { get; set; } = new List<Utilisateur>();
}
