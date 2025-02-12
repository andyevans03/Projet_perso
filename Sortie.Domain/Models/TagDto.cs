using System;
using System.Collections.Generic;
using Sortie.Domain.Common;

namespace Sortie.Infrastructure.Persistence.Entities;

public partial class TagDto : BaseDto
{
    public int Id { get; set; }

    public string Titre { get; set; } = null!;
}
