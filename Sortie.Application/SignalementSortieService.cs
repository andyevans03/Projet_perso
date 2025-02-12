using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Application.Contracts;
using Sortie.Infrastructure.Persistence.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application
{
    public class SignalementSortieService : ISignalementSortieService
    {
        private readonly ISignalementSortieRepository SignalementSortieRepository;

        public SignalementSortieService(ISignalementSortieRepository s)
        {
            this.SignalementSortieRepository = s;
        }

        public async Task<IEnumerable<SignalementSortieDto>> GetAll()
        {

            return await this.SignalementSortieRepository.GetAllAsync();
        }
    }
}
