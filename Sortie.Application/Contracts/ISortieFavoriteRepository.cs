using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ISortieFavoriteRepository : IAsyncRepository<SortieFavoriteDto>
    {
        Task<IEnumerable<SortieFavoriteDto>> GetAllAsync();

        Task<IEnumerable<SortieFavoriteDto>> GetAllById(int id);

        Task<SortieFavoriteDto> Create(SortieFavoriteDto s);

        Task<bool> Delete(int idUtilisateur, int idSortie);




        // Task<SortieFavoriteDto> GetById(int id);


    }
}