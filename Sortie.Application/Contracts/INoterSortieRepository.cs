using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;

namespace Sortie.Application.Contracts
{
    public interface INoterSortieRepository : IAsyncRepository<NoterSortieDto>
    {
        Task<IEnumerable<NoterSortieDto>> GetAllAsync();

    }
}