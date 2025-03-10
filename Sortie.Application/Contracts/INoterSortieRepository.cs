using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface INoterSortieRepository : IAsyncRepository<NoterSortieDto>
    {
        Task<IEnumerable<NoterSortieDto>> GetAllAsync();

        Task<IEnumerable<SortieDto>> GetSortiesNoterParUtilisateur(int idUtilisateur);
        Task<IEnumerable<UtilisateurDto>> GetNoteursDeSortie(int idSortie);
        Task<NoterSortieDto> CreateNoteSortie(NoterSortieDto note);
        Task<NoterSortieDto> ModifyNoteSortie(NoterSortieDto note);
        Task<bool> DeleteNoteSortie(int idSortie, int idUtilisateur);

    }
}