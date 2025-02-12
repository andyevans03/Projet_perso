using System;
using System.Collections.Generic;
using Sortie.Domain.Common;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class ParticipationDto : BaseDto
{
    public int IdUtilisateur { get; set; }

    public int IdSortie { get; set; }

    public DateTime DateParticipation { get; set; }
}
