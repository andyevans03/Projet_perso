using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class SortieFavorite
{
    public int IdUtilisateur { get; set; }

    public int IdSortie { get; set; }

    public DateTime? DateLike { get; set; }

    public virtual Sortie IdSortieNavigation { get; set; } = null!;

    public virtual Utilisateur IdUtilisateurNavigation { get; set; } = null!;
}
