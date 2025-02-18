using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class SignalementCommentaire
{
    public int Id { get; set; }

    public string Raison { get; set; } = null!;

    public DateTime? Date { get; set; }

    public int IdCommentaire { get; set; }

    public int IdUtilisateur { get; set; }

    public string StatutSignalementCommentaire { get; set; } = null!;

    public virtual Commentaire IdCommentaireNavigation { get; set; } = null!;

    public virtual Utilisateur IdUtilisateurNavigation { get; set; } = null!;
}
