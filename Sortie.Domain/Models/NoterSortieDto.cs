using System;
using System.Collections.Generic;
using Sortie.Domain.Common;

namespace Sortie.Domain.Models;

public partial class NoterSortieDto : BaseDto
{
    public int IdSortie { get; set; }

    public int IdUtilisateur { get; set; }

    public DateTime? DateNotation { get; set; }

    public int Note { get; set; }
}
