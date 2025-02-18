using System;
using System.Collections.Generic;
using Sortie.Domain.Common;
using Sortie.Domain.Models;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class SortieFavoriteDto: BaseDto
{
    // public int IdUtilisateur { get; set; }

    public int IdUtilisateur{ get; set; }

    public int IdSortie { get; set; }

    public DateTime? DateLike { get; set; }

    // public SortieDto? Sortie { get; set; } // Détails de la sortie

    
}
