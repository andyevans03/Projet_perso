using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Enums;
using Sortie.Application.Dtos;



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

        Task<SortieDto?> ChangerStatutAsync(int Id, StatutSortieEnum nouveauStatut);

        Task<bool> AddSortie(SortieDto sortieDto);

        Task<SortieDto> GetSortieById(int id);

        Task UpdateAsync(SortieDto sortieDto);

        Task<bool> DeleteAsync(int id);

        Task<bool> PublierSorties(int id);

        Task<bool> EnregistrerBrouillonAsync(int id);

        Task<bool> SupprimerBrouillonsAsync(int id);

        Task<IEnumerable<SortieDto>> SearchSortiesByTitle(string title);

        Task<IEnumerable<SortieDto>> SearchSortiesByDescription(string description);

        Task<IEnumerable<SortieDto>> GetSortiesCreerParUtilisateur( int idUtilisateur);


        Task<IEnumerable<SortieDto>> GetPopularSortiesAsync(int top);

<<<<<<< HEAD
        Task<IEnumerable<CategorieStatDto>> GetNombreSortiesParCategorie();

        Task<bool> EstReserveeParUtilisateur(int sortieId, int utilisateurId);
=======
        Task<int> GetTotalParticipantsAcrossSorties();

>>>>>>> 124-statistiques

    }
}
