using System;
using System.Collections.Generic;
using Sortie.Domain.Common;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class NoterSortieDto : BaseDto
{
    public int IdSortie { get; set; }

    public int IdUtilisateur { get; set; }

    public DateTime? DateNotation { get; set; }

    public int Note { get; set; }
}
