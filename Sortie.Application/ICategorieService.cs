using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface ICategorieService
    {
        Task<IEnumerable<CategorieDto>> GetAll();
        Task<CategorieDto?> GetById(int id);
<<<<<<< HEAD
        Task<CategorieDto> CreateAsync(CategorieDto categorieDto);
        Task<CategorieDto?> Update(int id, CategorieDto categorieDto);
        Task<bool> DeleteAsync(int id);
=======
        Task<bool> DeleteCategorie(int id);
        Task<bool> CreateCategorie(String nouveauTitre);
        Task<bool> ModifyCategorie(String titre, int id);

>>>>>>> 8f718f00b361998713dae9bf74b601c48896da88

    }
}
