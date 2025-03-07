using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Application.Contracts;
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

        public async Task<SignalementSortieDto> GetById(int id)
        {
            return await this.SignalementSortieRepository.GetById(id);
        }

        public async Task<SignalementSortieDto> Create(SignalementSortieDto s)
        {

            return await this.SignalementSortieRepository.Create(s);
        }

        public async Task<SignalementSortieDto> UpdateSignalement(int id, String statut)
        {
            return await this.SignalementSortieRepository.UpdateSignalement(id, statut);
        }

        public async Task<SignalementSortieDto> DeleteSortie(int id)
        {
            return await this.SignalementSortieRepository.DeleteSortie(id);
        }

    }
}
