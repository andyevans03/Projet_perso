using System;
using System.Collections.Generic;
using Sortie.Domain.Common;

namespace Sortie.Domain.Models
{
    public partial class CategorieDto : BaseDto
    {
        public int Id { get; set; }

        public string Titre { get; set; } = null!;

        public string? Image { get; set; }


    }
}
