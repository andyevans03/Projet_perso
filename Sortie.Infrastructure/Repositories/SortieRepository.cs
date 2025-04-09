using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Enums;
using Sortie.Application.Dtos;


namespace Sortie.Infrastructure.Repositories
{
    public class SortieRepository : RepositoryBase<SortieDto>, ISortieRepository
    {
        private readonly IMapper _mapper;

        public SortieRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public new async Task<IEnumerable<SortieDto>> GetAllAsync()
        {
            var sortieList = await _dbContext.Sorties
                .Include(s => s.Participations)
                .ThenInclude(u => u.IdUtilisateurNavigation)
                .Include(s => s.Commentaires)
                .Include(s => s.Tags)
                .Include(s => s.Categories)
                .Include(s => s.NoterSorties)
                .ToListAsync();

            var sortieDtoList = _mapper.Map<List<SortieDto>>(sortieList);

            return sortieDtoList;
        }

        public async Task<SortieDto> GetById(int id)
        {
            var sortie = await _dbContext.Sorties
                 .Include(s => s.Participations)
                 .ThenInclude(u => u.IdUtilisateurNavigation)
                 .Include(s => s.Tags)
                 .Include(s => s.IdUtilisateurNavigation)
                 .Include(s => s.NoterSorties)
                 .Include(s => s.Categories)
                 .FirstOrDefaultAsync(x => x.Id == id);
            return _mapper.Map<SortieDto>(sortie);
        }

        // Fait un filtrage inclusif
        public async Task<IList<SortieDto>> GetSortiesByFiltres(FiltreSortie filtres)
        {
            var sortieList = await _dbContext.Sorties
                .Include(s => s.Participations)
                .ThenInclude(u => u.IdUtilisateurNavigation)
                .Include(s => s.Commentaires)
                .Include(s => s.Tags)
                .Include(s => s.Categories)
                .ToListAsync();

            var query = _mapper.Map<List<SortieDto>>(sortieList).AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtres.Nom))
            {
                query = query.Where(p => p.Titre.Contains(filtres.Nom, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filtres.Lieu))
            {
                query = query.Where(p => p.Lieu.Contains(filtres.Lieu, StringComparison.OrdinalIgnoreCase));
            }

            if (filtres.PrixMinimum.HasValue)
            {
                query = query.Where(p => p.Prix >= filtres.PrixMinimum);
            }

            if (filtres.PrixMaximum.HasValue)
            {
                query = query.Where(p => p.Prix <= filtres.PrixMaximum);
            }

            if (filtres.NbrParticipant.HasValue)
            {
                // TODO: Ajouter le filtrage sur le nombre de participants
                query = query.Where(p => p.NbrParticipant == filtres.NbrParticipant);
            }

            if (filtres.AujourdHui)
            {
                var today = DateTime.Today;
                query = query.Where(s => s.DateSortie.Date == today);
            }
            if (filtres.Demain)
            {
                var tomorrow = DateTime.Today.AddDays(1);
                query = query.Where(s => s.DateSortie.Date == tomorrow);
            }
            if (filtres.CetteSemaine)
            {
                var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Monday);
                var endOfWeek = startOfWeek.AddDays(6);
                query = query.Where(s => s.DateSortie.Date >= startOfWeek && s.DateSortie.Date <= endOfWeek);
            }
            if (filtres.CeWeekend)
            {
                var saturday = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + (int)DayOfWeek.Saturday);
                var sunday = saturday.AddDays(1);
                query = query.Where(s => s.DateSortie.Date >= saturday && s.DateSortie.Date <= sunday);
            }

            if (filtres.SemaineProchaine)
            {
                var startOfNextWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 7 + (int)DayOfWeek.Monday);
                var endOfNextWeek = startOfNextWeek.AddDays(6);
                query = query.Where(s => s.DateSortie.Date >= startOfNextWeek && s.DateSortie.Date <= endOfNextWeek);
            }

            if (filtres.WeekendProchain)
            {
                var nextSaturday = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 7 + (int)DayOfWeek.Saturday);
                var nextSunday = nextSaturday.AddDays(1);
                query = query.Where(s => s.DateSortie.Date >= nextSaturday && s.DateSortie.Date <= nextSunday);
            }

            if (filtres.MoisProchain)
            {
                var firstDayNextMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1);
                var lastDayNextMonth = firstDayNextMonth.AddMonths(1).AddDays(-1);
                query = query.Where(s => s.DateSortie.Date >= firstDayNextMonth && s.DateSortie.Date <= lastDayNextMonth);
            }

            if (filtres.Date.HasValue)
            {
                query = query.Where(s => s.DateSortie.Date == filtres.Date.Value.Date);
            }

            if (filtres.Gratuit.HasValue)
            {
                if (filtres.Gratuit.Value)
                    query = query.Where(s => s.Prix == 0);
                else
                    query = query.Where(s => s.Prix > 0);
            }


            if (filtres.IdCategories != null && filtres.IdCategories.Any())
            {
                var categoryIds = filtres.IdCategories.ToHashSet();
                query = query.Where(p => p.Categories.Any(c => categoryIds.Contains(c.Id)));
            }

            if (filtres.IdTags != null && filtres.IdTags.Any())
            {
                var tagIds = filtres.IdTags.ToHashSet();
                query = query.Where(p => p.Tags.Any(t => tagIds.Contains(t.Id)));
            }


            var sortieDtoList = query.ToList();

            return sortieDtoList;

        }

        public async Task<IEnumerable<UtilisateurDto>> GetParticipantsBySortieId(int sortieId)
        {
            var participants = await _dbContext.Participations
                .Where(p => p.IdSortie == sortieId)
                .Include(p => p.IdUtilisateurNavigation)
                .Select(p => p.IdUtilisateurNavigation)
                .ToListAsync();
            return _mapper.Map<List<UtilisateurDto>>(participants);
        }
        public async Task<IEnumerable<ParticipationDto>> GetReservations(int id)
        {
            var participationsList = await _dbContext.Participations
                .Where(x => x.IdSortie == id)
                .Include(p => p.IdUtilisateurNavigation)
                .Include(p => p.IdSortieNavigation)
                .ToListAsync();

            var participationDtoList = _mapper.Map<List<ParticipationDto>>(participationsList);

            return participationDtoList;
        }
        public async Task<bool> DeleteReservation(int idUtilisateur, int idSortie)
        {
            var participation = await _dbContext.Participations
                .Where(p => p.IdUtilisateur == idUtilisateur && p.IdSortie == idSortie)
                .FirstOrDefaultAsync();

            if (participation == null)
                return false;

            _dbContext.Participations.Remove(participation);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SortieDto>> GetRecentSorties(int lastDays)
        {
            var dateLimite = DateTime.UtcNow.AddDays(-lastDays);

            var sorties = await _dbContext.Sorties
                .Where(s => s.DateCreation >= dateLimite)
                .OrderByDescending(s => s.DateCreation)
                .Include(s => s.Participations)
                .ThenInclude(u => u.IdUtilisateurNavigation)
                .Include(s => s.Tags)
                .Include(s => s.Categories)
                .ToListAsync();

            return _mapper.Map<List<SortieDto>>(sorties);
        }



        public async Task<bool> AddSortie(SortieDto sortieDto)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                // Vérifier si l'utilisateur existe
                var utilisateur = await _dbContext.Utilisateurs.FindAsync(sortieDto.IdUtilisateurDto);
                if (utilisateur == null) return false;

                // Créer la nouvelle sortie
                var sortie = new Sortie.Infrastructure.Persistence.Entities.Sortie
                {
                    Titre = sortieDto.Titre,
                    Description = sortieDto.Description,
                    DateSortie = sortieDto.DateSortie,
                    Latitude = sortieDto.Latitude,
                    Longitude = sortieDto.Longitude,
                    GooglePlaceId = sortieDto.GooglePlaceId,
                    Lieu = sortieDto.Lieu,
                    MaxParticipant = sortieDto.MaxParticipant,
                    DateCreation = DateTime.UtcNow,
                    ImageUrl = sortieDto.ImageUrl,
                    Image1 = sortieDto.Image1,
                    Image2 = sortieDto.Image2,
                    Image3 = sortieDto.Image3,
                    Image4 = sortieDto.Image4,
                    Image5 = sortieDto.Image5,
                    Actif = sortieDto.Actif,
                    Prix = sortieDto.Prix,
                    IdUtilisateur = sortieDto.IdUtilisateurDto,
                    StatutSortie = sortieDto.StatutSortie
                };

                // Ajouter la sortie
                await _dbContext.Sorties.AddAsync(sortie);
                await _dbContext.SaveChangesAsync();

                // Gestion des catégories
                if (sortieDto.CategoryIds != null && sortieDto.CategoryIds.Any())
                {
                    foreach (var categoryId in sortieDto.CategoryIds)
                    {
                        var category = await _dbContext.Categories.FindAsync(categoryId);
                        if (category != null)
                        {
                            sortie.Categories.Add(category);
                        }
                    }
                    await _dbContext.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                // Log l'erreur (ex)
                return false;
            }
        }

        public async Task UpdateAsync(SortieDto sortieDto)
        {
            var sortie = await _dbContext.Sorties.FindAsync(sortieDto.Id);

            var categoryList = new List<Categorie>();

            foreach (var categoryId in sortieDto.CategoryIds)
            {
                var category = await _dbContext.Categories.FindAsync(categoryId);
                categoryList.Add(category);
            }
            if (sortie != null)
            {
                sortie.Titre = sortieDto.Titre;
                sortie.Description = sortieDto.Description;
                sortie.DateSortie = sortieDto.DateSortie;
                sortie.Latitude = sortieDto.Latitude;
                sortie.Longitude = sortieDto.Longitude;
                sortie.GooglePlaceId = sortieDto.GooglePlaceId;
                sortie.Lieu = sortieDto.Lieu;
                sortie.MaxParticipant = sortieDto.MaxParticipant;
                sortie.DateMaj = sortieDto.DateMaj;
                sortie.ImageUrl = sortieDto.ImageUrl;
                sortie.Image1 = sortieDto.Image1;
                sortie.Image2 = sortieDto.Image2;
                sortie.Image3 = sortieDto.Image3;
                sortie.Image4 = sortieDto.Image4;
                sortie.Image5 = sortieDto.Image5;
                sortie.Actif = sortieDto.Actif;
                sortie.Prix = sortieDto.Prix;
                sortie.Categories = categoryList;
            }
            await _dbContext.SaveChangesAsync();
        }

        public async Task<SortieDto> GetSortieById(int id)
        {
            var sortie = await _dbContext.Sorties
                .Where(s => s.Id == id)
                .Include(s => s.Categories) // Charge les catégories associées
                .FirstOrDefaultAsync();

            if (sortie == null)
            {
                return null;
            }

            // Mapper l'entité Sortie en DTO
            return new SortieDto
            {
                Id = sortie.Id,
                Titre = sortie.Titre,
                Description = sortie.Description,
                DateSortie = sortie.DateSortie,
                Latitude = sortie.Latitude,
                Longitude = sortie.Longitude,
                GooglePlaceId = sortie.GooglePlaceId,
                Lieu = sortie.Lieu,
                NbrParticipant = sortie.NbrParticipant,
                MaxParticipant = sortie.MaxParticipant,
                DateMaj = sortie.DateMaj,
                DateCreation = sortie.DateCreation,
                ImageUrl = sortie.ImageUrl,
                Image1 = sortie.Image1,
                Image2 = sortie.Image2,
                Image3 = sortie.Image3,
                Image4 = sortie.Image4,
                Image5 = sortie.Image5,
                Prix = sortie.Prix,
                Actif = sortie.Actif,
                Statut = sortie.Statut,
                StatutSortie = sortie.StatutSortie,
                IdUtilisateurDto = sortie.IdUtilisateur,
                Categories = sortie.Categories?.Select(c => new CategorieDto
                {
                    Id = c.Id,
                    Titre = c.Titre
                    // Ajoutez d'autres propriétés si nécessaire
                }).ToList() ?? new List<CategorieDto>()
            };
        }

        // Supprimer une sortie par son ID
        public async Task<bool> DeleteAsync(int id)
        {
            var sortie = await _dbContext.Sorties.FindAsync(id);
            if (sortie != null)
            {
                _dbContext.Sorties.Remove(sortie);
                await _dbContext.SaveChangesAsync();
                return true; // Suppression réussie
            }
            return false; // Aucune sortie trouvée
        }


        public async Task<SortieDto?> ChangerStatutAsync(int Id, StatutSortieEnum nouveauStatut)
        {
            var sortie = await _dbContext.Sorties.FindAsync(Id);
            if (sortie == null)
                return null; // Retourne null si la sortie n'existe pas

            sortie.StatutSortie = nouveauStatut.ToString(); // Mise à jour du statut
            await _dbContext.SaveChangesAsync(); // Sauvegarde en base

            return _mapper.Map<SortieDto>(sortie); // Retourne la sortie modifiée
        }


        public async Task<bool> PublierSorties(int id)
        {
            var sortie = await _dbContext.Sorties.FindAsync(id);
            if (sortie == null)
                return false; // Si la sortie n'existe pas, on retourne false

            sortie.StatutSortie = StatutSortieEnum.Publiee.ToString();
            await _dbContext.SaveChangesAsync();

            return true; // Retourne true si la sortie a été trouvée et modifiée
        }


        public async Task<bool> EnregistrerBrouillonAsync(int id)
        {
            var sortie = await _dbContext.Sorties.FindAsync(id);
            if (sortie == null)
                return false; // Si la sortie n'existe pas, on retourne false

            sortie.StatutSortie = StatutSortieEnum.Brouillon.ToString();
            await _dbContext.SaveChangesAsync();
            return true; // Retourne true si la sortie a été trouvée et modifiée
        }


        // Supprimer une sortie en brouillon
        public async Task<bool> SupprimerBrouillonsAsync(int id)
        {
            var sortie = await _dbContext.Sorties.FindAsync(id);
            if (sortie == null || sortie.StatutSortie != StatutSortieEnum.Brouillon.ToString())
            {
                return false; // Si la sortie n'existe pas ou n'est pas en brouillon
            }

            _dbContext.Sorties.Remove(sortie);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SortieDto>> SearchSortiesByTitle(string title)
        {
            var sorties = await _dbContext.Sorties
                .Where(s => s.Titre.Contains(title))
                .ToListAsync();

            return sorties.Select(s => new SortieDto
            {
                Id = s.Id,
                Titre = s.Titre,
                Description = s.Description,
                DateSortie = s.DateSortie,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Lieu = s.Lieu,
                NbrParticipant = s.NbrParticipant,
                MaxParticipant = s.MaxParticipant,
                DateMaj = s.DateMaj,
                DateCreation = s.DateCreation,
                ImageUrl = s.ImageUrl,
                Statut = s.Statut,
                StatutSortie = s.StatutSortie,
                Actif = s.Actif,
                Prix = s.Prix
            }).ToList();
        }

        public async Task<IEnumerable<SortieDto>> SearchSortiesByDescription(string description)
        {
            var sorties = await _dbContext.Sorties
                .Where(s => s.Description != null && s.Description.Contains(description))
                .ToListAsync();

            return sorties.Select(s => new SortieDto
            {
                Id = s.Id,
                Titre = s.Titre,
                Description = s.Description,
                DateSortie = s.DateSortie,
                Latitude = s.Latitude,
                Longitude = s.Longitude,
                Lieu = s.Lieu,
                NbrParticipant = s.NbrParticipant,
                MaxParticipant = s.MaxParticipant,
                DateMaj = s.DateMaj,
                DateCreation = s.DateCreation,
                ImageUrl = s.ImageUrl,
                Statut = s.Statut,
                StatutSortie = s.StatutSortie,
                Actif = s.Actif,
                Prix = s.Prix
            }).ToList();
        }

        public async Task<IEnumerable<SortieDto>> GetSortiesCreerParUtilisateur(int idUtilisateur)
        {
            var sorties = await _dbContext.Sorties.Where(s => s.IdUtilisateur == idUtilisateur).ToListAsync();

            return _mapper.Map<List<SortieDto>>(sorties);

        }


        public async Task<IEnumerable<SortieDto>> GetPopularSortiesAsync(int top)
        {
            return await _dbContext.Sorties
                .Include(s => s.Participations)
                .OrderByDescending(s => s.Participations.Count)
                .Take(top)
                .Select(s => new SortieDto
                {
                    Id = s.Id,
                    Titre = s.Titre,
                    Description = s.Description,
                    DateSortie = s.DateSortie,
                    Latitude = s.Latitude,
                    Longitude = s.Longitude,
                    GooglePlaceId = s.GooglePlaceId,
                    Lieu = s.Lieu,
                    NbrParticipant = s.Participations.Count,
                    MaxParticipant = s.MaxParticipant,
                    DateMaj = s.DateMaj,
                    DateCreation = s.DateCreation,
                    ImageUrl = s.ImageUrl,
                    Actif = s.Actif,
                    Prix = s.Prix,
                    Statut = s.Statut,
                    StatutSortie = s.StatutSortie,
                    IdUtilisateurDto = s.IdUtilisateur,
                    Note = s.NoterSorties.Any() ? s.NoterSorties.Average(ns => ns.Note) : 0
                })
                .ToListAsync();
        }

<<<<<<< HEAD
        public async Task<IEnumerable<CategorieStatDto>> GetNombreSortiesParCategorie()
        {
            var result = await _dbContext.Sorties
                .Include(s => s.Categories)
                .SelectMany(s => s.Categories)
                .GroupBy(c => new { c.Id, c.Titre })
                .Select(g => new CategorieStatDto
                {
                    Id = g.Key.Id,
                    Titre = g.Key.Titre,
                    NombreSorties = g.Count()
                })
                .ToListAsync();

            return result;
        }

        public async Task<bool> EstReserveeParUtilisateur(int sortieId, int utilisateurId)
        {
            return await _dbContext.Participations
                .AnyAsync(p => p.IdSortie == sortieId && p.IdUtilisateur == utilisateurId);
        }
=======
        public async Task<int> GetTotalParticipantsAcrossSorties()
        {
            return await _dbContext.Sorties.SumAsync(s => s.NbrParticipant);
        }

>>>>>>> 124-statistiques



    }
}


