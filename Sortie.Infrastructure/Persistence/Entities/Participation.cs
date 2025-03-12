using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class Participation
{
    public int IdUtilisateur { get; set; }

    public int IdSortie { get; set; }

    public DateTime DateParticipation { get; set; }

    public string StatutParticipation { get; set; } = null!;

    public virtual Sortie IdSortieNavigation { get; set; } = null!;

    public virtual Utilisateur IdUtilisateurNavigation { get; set; } = null!;
}
