using Sortie.Domain.Entities;
using Sortie.Domain.Models;


namespace Sortie.Application.Contracts
{
    public interface ICategorieRepository : IAsyncRepository<CategorieDto>
    {
        Task<IEnumerable<CategorieDto>> GetAllAsync();
        Task<CategorieDto?> GetByIdAsync(int id);

        Task<bool> DeleteCategorie(int id);
        Task<bool> CreateCategorie(String nouveauTitre);
        Task<bool> ModifyCategorie(String titre,int id);

    }
}