using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ITagRepository : IAsyncRepository<TagDto>
    {
        Task<IEnumerable<TagDto>> GetAllAsync();

    }
}