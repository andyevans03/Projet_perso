using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public class SortieService : ISortieService
    {
        private readonly ISortieRepository SortieRepository;

        public SortieService(ISortieRepository SortieRepository)
        {
            this.SortieRepository = SortieRepository;
        }

        public async Task<IEnumerable<SortieDto>> GetAll()
        {

            return await this.SortieRepository.GetAllAsync();
        }

        public async Task<SortieDto> GetById(int id)
        {
            return await this.SortieRepository.GetById(id);
        }

        public async Task<IList<SortieDto>> GetSortiesByFiltres(FiltreSortie filtres)
        {
            return await this.SortieRepository.GetSortiesByFiltres(filtres);
        }
        public async Task<IEnumerable<UtilisateurDto>> GetParticipants(int sortieId)
        {
            return await this.SortieRepository.GetParticipantsBySortieId(sortieId);
        }

        public async Task<IEnumerable<ParticipationDto>> GetReservations(int id)
        {

            return await this.SortieRepository.GetReservations(id);
        }

        public async Task<bool> DeleteReservation(int idUtilisateur, int idSortie)
        {
            return await SortieRepository.DeleteReservation(idUtilisateur, idSortie);
        }

        public async Task<IEnumerable<SortieDto>> GetRecentSorties(int lastDays)
        {
            return await this.SortieRepository.GetRecentSorties(lastDays);
        }



    }
}
