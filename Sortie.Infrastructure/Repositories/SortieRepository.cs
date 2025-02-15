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
                .Include(s => s.IdTags)

                .ToListAsync();

            var sortieDtoList = _mapper.Map<List<SortieDto>>(sortieList);

            return sortieDtoList;
        }

        public async Task<SortieDto> GetById(int id)
        {
            var sortie = await _dbContext.Sorties.Include(s => s.Participations).ThenInclude(u => u.IdUtilisateurNavigation).FirstOrDefaultAsync(x => x.Id == id);
            return _mapper.Map<SortieDto>(sortie);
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
    }
}
