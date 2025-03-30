using Sortie.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Enums;
using Newtonsoft.Json;


namespace Sortie.Domain.Models
{
    public class SortieDto : BaseDto
    {
        public int Id { get; set; }
        public string Titre { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime DateSortie { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? GooglePlaceId { get; set; }

        public string Lieu { get; set; } = null!;

        public int NbrParticipant { get; set; }

        public int MaxParticipant { get; set; }

        public DateTime? DateMaj { get; set; }

        public DateTime? DateCreation { get; set; }

        public string? ImageUrl { get; set; }

        public string? Image1 { get; set; }

        public string? Image2 { get; set; }

        public string? Image3 { get; set; }

        public string? Image4 { get; set; }

        public string? Image5 { get; set; }

        public bool Actif { get; set; }

        public double? Prix { get; set; }

        public string Statut { get; set; } = null!;

        public string StatutSortie { get; set; } = StatutSortieEnum.EnAttente.ToFriendlyString();

        public int IdUtilisateurDto { get; set; }

        public double? Note { get; set; }

        [JsonIgnore]
        public UtilisateurDto IdUtilisateurNavigation { get; set; } = null!;

        [JsonIgnore]
        public virtual ICollection<UtilisateurDto> Participants { get; set; } = new List<UtilisateurDto>();

        [JsonIgnore] public virtual ICollection<CommentaireDto> Commentaires { get; set; } = new List<CommentaireDto>();
        [JsonIgnore] public virtual ICollection<TagDto> Tags { get; set; } = new List<TagDto>();
        [JsonIgnore] public virtual ICollection<CategorieDto> Categories { get; set; } = new List<CategorieDto>();
        public List<int> CategoryIds { get; set; } = new List<int>();
        public virtual ICollection<SignalementSortieDto> SignalementSorties { get; set; } = new List<SignalementSortieDto>();

    }
}
