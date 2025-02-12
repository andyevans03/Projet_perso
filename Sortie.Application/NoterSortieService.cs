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
    public class NoterSortieService : INoterSortieService
    {
        private readonly INoterSortieRepository NoterSortieRepository;

        public NoterSortieService(INoterSortieRepository NoterSortieRepository)
        {
            this.NoterSortieRepository = NoterSortieRepository;
        }

        public async Task<IEnumerable<NoterSortieDto>> GetAll()
        {

            return await this.NoterSortieRepository.GetAllAsync();
        }
    }
}
