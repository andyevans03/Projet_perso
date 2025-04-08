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
        Task<CategorieDto> CreateAsync(CategorieDto categorieDto);
        Task<CategorieDto?> Update(int id, CategorieDto categorieDto);
        Task<bool> DeleteAsync(int id);

        

    }
}
