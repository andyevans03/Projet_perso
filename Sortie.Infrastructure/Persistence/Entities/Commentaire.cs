using System;
using System.Collections.Generic;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class Commentaire
{
    public int Id { get; set; }

    public string Contenu { get; set; } = null!;

    public DateTime? DateCreation { get; set; }

    public int IdUtilisateur { get; set; }

    public int IdSortie { get; set; }

    public string StatutCommentaire { get; set; } = null!;

    public virtual Sortie IdSortieNavigation { get; set; } = null!;

    public virtual Utilisateur IdUtilisateurNavigation { get; set; } = null!;

    public virtual ICollection<SignalementCommentaire> SignalementCommentaires { get; set; } = new List<SignalementCommentaire>();
}
