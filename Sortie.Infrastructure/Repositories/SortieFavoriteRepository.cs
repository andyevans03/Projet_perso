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

        public async Task<SortieFavoriteDto> Create(SortieFavoriteDto sortieFavoriteDto)
        {
            if (sortieFavoriteDto == null)
            {
                throw new ArgumentNullException(nameof(sortieFavoriteDto), "SortieFavoriteDto cannot be null.");
            }

            // Mapper SortieFavoriteDto vers l'entité SortieFavorite
            var sortieFavoriteEntity = _mapper.Map<SortieFavorite>(sortieFavoriteDto);

            // Ajouter l'entité à la base de données
            _dbContext.SortieFavorites.Add(sortieFavoriteEntity);

            // Sauvegarder les changements
            await _dbContext.SaveChangesAsync();

            // Mapper l'entité créée vers SortieFavoriteDto pour le retour
            var createdSortieFavoriteDto = _mapper.Map<SortieFavoriteDto>(sortieFavoriteEntity);

            return createdSortieFavoriteDto;
        }

        public async Task<bool> Delete(int idUtilisateur, int idSortie)
        {
            var sortieFavorite = await _dbContext.SortieFavorites
                .FirstOrDefaultAsync(sf => sf.IdUtilisateur == idUtilisateur && sf.IdSortie == idSortie);

            if (sortieFavorite == null)
            {
                return false;
            }

            _dbContext.SortieFavorites.Remove(sortieFavorite);
            await _dbContext.SaveChangesAsync();

            return true;
        }

    }
}
