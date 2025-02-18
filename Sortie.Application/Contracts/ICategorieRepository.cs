using Sortie.Domain.Entities;
using Sortie.Domain.Models;


namespace Sortie.Application.Contracts
{
    public interface ICategorieRepository : IAsyncRepository<CategorieDto>
    {
        Task<IEnumerable<CategorieDto>> GetAllAsync();
        Task<CategorieDto?> GetByIdAsync(int id);
        Task<CategorieDto> CreateAsync(CategorieDto categorieDto);
        Task<CategorieDto?> UpdateAsync(int id, CategorieDto categorieDto);
        Task<bool> DeleteAsync(int id);


<<<<<<< HEAD
=======
        Task<bool> DeleteCategorie(int id);
        Task<bool> CreateCategorie(String nouveauTitre);
        Task<bool> ModifyCategorie(String titre,int id);

>>>>>>> 8f718f00b361998713dae9bf74b601c48896da88
    }
}