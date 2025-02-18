using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public class SortieFavoriteService : ISortieFavoriteService
    {
        private readonly ISortieFavoriteRepository SortieFavoriteRepository;

        public SortieFavoriteService(ISortieFavoriteRepository SortieFavoriteRepository)
        {
            this.SortieFavoriteRepository = SortieFavoriteRepository;
        }

        public async Task<IEnumerable<SortieFavoriteDto>> GetAll()
        {

            return await this.SortieFavoriteRepository.GetAllAsync();
        }

        public async Task<IEnumerable<SortieFavoriteDto>> GetAllById(int id)
        {
            return await this.SortieFavoriteRepository.GetAllById(id);
        }

        public async Task<SortieFavoriteDto> Create(SortieFavoriteDto s)
        {

            return await this.SortieFavoriteRepository.Create(s);
        }
    }
}
