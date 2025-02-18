using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class SignalementSortie
{
    public int Id { get; set; }

    public string Raison { get; set; } = null!;

    public DateTime? DateSignalement { get; set; }

    public int IdSortie { get; set; }

    public int IdUtilisateur { get; set; }

    public string StatutSignalementSortie { get; set; } = null!;

    public virtual Sortie IdSortieNavigation { get; set; } = null!;

    public virtual Utilisateur IdUtilisateurNavigation { get; set; } = null!;
}
