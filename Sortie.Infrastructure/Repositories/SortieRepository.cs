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

namespace Sortie.Infrastructure.Repositories
{
    public class SortieRepository : RepositoryBase<SortieDto>, ISortieRepository
    {
        private readonly IMapper _mapper;

        public SortieRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<SortieDto>> GetAllAsync()
        {
            var sortieList = await _dbContext.Sorties
                .Include(s => s.Participations)
                .ThenInclude(u => u.IdUtilisateurNavigation)
                .Include(s => s.Commentaires)
                .Include(s => s.Tags)
                .Include(s => s.Categories)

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

            if (filtres.Date.HasValue)
            {
                // TODO: Ajouter le filtrage sur la date
                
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






    }
}


