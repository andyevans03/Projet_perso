using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class NoterSortie
{
    public int IdSortie { get; set; }

    public int IdUtilisateur { get; set; }

    public DateTime? DateNotation { get; set; }

    public int Note { get; set; }

    public virtual Sortie IdSortieNavigation { get; set; } = null!;

    public virtual Utilisateur IdUtilisateurNavigation { get; set; } = null!;
}
