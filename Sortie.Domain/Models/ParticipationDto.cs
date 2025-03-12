using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sortie.Domain.Common;

namespace Sortie.Domain.Models;

public partial class ParticipationDto : BaseDto
{
    public int IdUtilisateur { get; set; }
    
    public int IdSortie { get; set; }
    public DateTime DateParticipation { get; set; }
    public string StatutParticipation { get; set; } = null!;
    public virtual UtilisateurDto Utilisateur { get; set; } = null!;
    public virtual SortieDto Sortie { get; set; } = null!;
}
