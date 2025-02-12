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
    public class SortieFavoriteRepository : RepositoryBase<SortieFavoriteDto>, ISortieFavoriteRepository
    {
        private readonly IMapper _mapper;

        public SortieFavoriteRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<SortieFavoriteDto>> GetAllAsync()
        {
            var SortieFavoriteList = await _dbContext.SortieFavorites.ToListAsync();

            var SortieFavoriteEntityList = _mapper.Map<List<SortieFavoriteDto>>(SortieFavoriteList);

            return SortieFavoriteEntityList;
        }

        public async Task<IEnumerable<SortieFavoriteDto>> GetAllById(int id)
        {
            var sortieFavorites = await _dbContext.SortieFavorites
                .Where(x => x.IdUtilisateur == id) // Filtrer par l'utilisateur
                .Include(x => x.IdSortieNavigation).ToListAsync(); // Charger les détails de la sortie associée
            var SortieFavoriteEntityList = _mapper.Map<List<SortieFavoriteDto>>(sortieFavorites);
            return SortieFavoriteEntityList;
        }

    }
}
