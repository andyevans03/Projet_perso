using AutoMapper;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Infrastructure.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<Utilisateur, UtilisateurDto>()
                .ForMember(s => s.Commentaires, opt => opt.MapFrom(src => src.Commentaires))
                .ForMember(s => s.Notations, opt => opt.MapFrom(src => src.NoterSorties))
                .ForMember(s => s.Participations, opt => opt.MapFrom(src => src.Participations.Select(p => p.IdSortie)))
                .ForMember(s => s.SignalementCommentaires, opt => opt.MapFrom(src => src.SignalementCommentaires))
                .ForMember(s => s.SignalementSorties, opt => opt.MapFrom(src => src.SignalementSorties))
                .ForMember(s => s.SortieFavorites, opt => opt.MapFrom(src => src.SortieFavorites))
                .ReverseMap();

            CreateMap<Sortie.Infrastructure.Persistence.Entities.Sortie, SortieDto>()
                .ForMember(s => s.Participants, opt => opt.MapFrom(src => src.Participations.Select(p => p.IdUtilisateurNavigation).ToList()))
                .ForMember(s => s.IdUtilisateurNavigation, opt => opt.MapFrom(src => src.IdUtilisateurNavigation)) // Mappage de la navigation
                .ForMember(s => s.Commentaires, opt => opt.MapFrom(src => src.Commentaires))
                .ForMember(s => s.Tags, opt => opt.MapFrom(src => src.Tags))
                .ForMember(s => s.Categories, opt => opt.MapFrom(src => src.Categories))
                .ForMember(s => s.IdUtilisateurDto, opt => opt.MapFrom(src => src.IdUtilisateur));  // Mapper simplement IdUtilisateur
                
 
            CreateMap<SortieDto, Sortie.Infrastructure.Persistence.Entities.Sortie>()
                .ForMember(s => s.IdUtilisateur, opt => opt.MapFrom(src => src.IdUtilisateurDto))// Mapper IdUtilisateur de SortieDto à Sortie
                .ForMember(s => s.IdUtilisateurNavigation, opt => opt.Ignore()) ;// Ignorer la propriété de navigation  
  
                
            CreateMap<Categorie, CategorieDto>()
                .ReverseMap();

            CreateMap<Tag, TagDto>()
                .ReverseMap();

            CreateMap<Participation, ParticipationDto>()
                .ForMember(p => p.Utilisateur, opt => opt.MapFrom(src => src.IdUtilisateurNavigation))
                .ForMember(p => p.Sortie, opt => opt.MapFrom(src => src.IdSortieNavigation))
                .ReverseMap();

            CreateMap<Commentaire, CommentaireDto>()
                .ForMember(c => c.SignalementCommentaires, opt => opt.MapFrom(src => src.SignalementCommentaires))
                .ForMember(c => c.NomUtilisateur, opt => opt.MapFrom(src => src.IdUtilisateurNavigation.Nom))
                .ForMember(c => c.NomSortie, opt => opt.MapFrom(src => src.IdSortieNavigation.Titre))
                .ReverseMap();

            CreateMap<SignalementSortieDto, SignalementSortie>()
                .ForMember(dest => dest.IdSortieNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.IdUtilisateurNavigation, opt => opt.Ignore());

            CreateMap<SignalementSortie, SignalementSortieDto>();

            CreateMap<SortieFavorite, SortieFavoriteDto>()
                .ReverseMap();

            CreateMap<NoterSortie, NoterSortieDto>()
                .ReverseMap();

            CreateMap<SignalementCommentaire, SignalementCommentaireDto>()
                .ReverseMap();
        }
    }
}
