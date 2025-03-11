using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ITagRepository : IAsyncRepository<TagDto>
    {
        Task<IEnumerable<TagDto>> GetAllAsync();
        Task<TagDto?> GetByIdAsync(int id);
        Task<TagDto> CreateAsync(TagDto tagDto);
        Task<bool> UpdateAsync(int id, TagDto tagDto);
        Task<bool> DeleteAsync(int id);
    }
}