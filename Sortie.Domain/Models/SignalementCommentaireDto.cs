using System;
using System.Collections.Generic;
using Sortie.Domain.Common;
using Sortie.Domain.Enums;

namespace Sortie.Domain.Models;

public partial class SignalementCommentaireDto : BaseDto
{
    public int Id { get; set; }

    public string Raison { get; set; } = null!;

    public DateTime? Date { get; set; }

    public int IdCommentaire { get; set; }

    public int IdUtilisateur { get; set; }

    public string StatutSignalementCommentaire { get; set; } = StatutSignalementSortieEnum.EnAttente.ToFriendlyString();

    //public virtual CommentaireDto IdCommentaireNavigation { get; set; } = null!;
    public string? ContentCommentaire { get; set; }
    public string? NomUtilisateur {get;set;}
    public string? PrenomUtilisateur { get; set; }
    public int? IdSortie { get; set; }
    

    

}
