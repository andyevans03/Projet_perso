using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;

namespace Sortie.Application.Contracts
{
    public interface ISortieFavoriteRepository : IAsyncRepository<SortieFavoriteDto>
    {
        Task<IEnumerable<SortieFavoriteDto>> GetAllAsync();

        Task<IEnumerable<SortieFavoriteDto>> GetAllById(int id);

        Task<SortieFavoriteDto> Create(SortieFavoriteDto s);



        // Task<SortieFavoriteDto> GetById(int id);


    }
}