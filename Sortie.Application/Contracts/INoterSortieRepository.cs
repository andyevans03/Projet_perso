using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface INoterSortieRepository : IAsyncRepository<NoterSortieDto>
    {
        Task<IEnumerable<NoterSortieDto>> GetAllAsync();

    }
}