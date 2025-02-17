using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sortie.Domain.Common;

namespace Sortie.Domain.Models;

public partial class ParticipationDto : BaseDto
{
    public DateTime DateParticipation { get; set; }

    public virtual UtilisateurDto Utilisateur { get; set; } = null!;

    public virtual SortieDto Sortie { get; set; } = null!;
}
