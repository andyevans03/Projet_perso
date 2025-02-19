using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application.Contracts
{
    public interface ISortieRepository : IAsyncRepository<SortieDto>
    {
        Task<IEnumerable<SortieDto>> GetAllAsync();

        Task<SortieDto> GetById(int id);

       Task<IList<SortieDto>> GetSortiesByFiltres(FiltreSortie filtres);

        Task<IEnumerable<UtilisateurDto>> GetParticipantsBySortieId(int sortieId);
        Task<IEnumerable<ParticipationDto>> GetReservations(int id);
        Task<bool> DeleteReservation(int idUtilisateur, int idSortie);

        Task<IEnumerable<SortieDto>> GetRecentSorties(int lastDays);




    }
}
