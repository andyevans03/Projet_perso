using Sortie.Domain.Entities;
using Sortie.Domain.Models;


namespace Sortie.Application.Contracts
{
    public interface ICategorieRepository : IAsyncRepository<CategorieDto>
    {
        Task<IEnumerable<CategorieDto>> GetAllAsync();
        Task<CategorieDto?> GetByIdAsync(int id);

      
    }
}