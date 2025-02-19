using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface ISortieService
    {
        Task<IEnumerable<SortieDto>> GetAll();

        Task<SortieDto> GetById(int id);

        Task<IList<SortieDto>> GetSortiesByFiltres(FiltreSortie filtres);

        Task<IEnumerable<UtilisateurDto>> GetParticipants(int sortieId);


        Task<IEnumerable<ParticipationDto>> GetReservations(int id);

        Task<bool> DeleteReservation(int idUtilisateur, int idSortie);

        Task<IEnumerable<SortieDto>> GetRecentSorties(int lastDays);



    }
}
