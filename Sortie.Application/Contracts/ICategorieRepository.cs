using Sortie.Domain.Entities;
using Sortie.Domain.Models;


namespace Sortie.Application.Contracts
{
    public interface ICategorieRepository : IAsyncRepository<CategorieDto>
    {
        Task<IEnumerable<CategorieDto>> GetAllAsync();
        Task<CategorieDto?> GetByIdAsync(int id);

<<<<<<< HEAD
        Task<bool> DeleteCategorie(int id);
        Task<bool> CreateCategorie(String nouveauTitre);
        Task<bool> ModifyCategorie(String titre,int id);

=======
>>>>>>> d1e53be142f6c444d4544a5e7a66cb7f8d229086
    }
}