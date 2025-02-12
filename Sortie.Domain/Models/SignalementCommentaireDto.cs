using System;
using System.Collections.Generic;
using Sortie.Domain.Common;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class SignalementCommentaireDto : BaseDto
{
    public int Id { get; set; }

    public string Raison { get; set; } = null!;

    public DateTime? Date { get; set; }

    public int IdCommentaire { get; set; }

    public int IdUtilisateur { get; set; }

    public string StatutSignalementCommentaire { get; set; } = null!;

}
