using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface ISortieFavoriteService
    {
        Task<IEnumerable<SortieFavoriteDto>> GetAll();

        Task<IEnumerable<SortieFavoriteDto>> GetAllById(int id);

        Task<SortieFavoriteDto> Create(SortieFavoriteDto s);

        Task<bool> Delete(int idUtilisateur, int idSortie);




        // Task<SortieFavoriteDto> GetById(int id);


    }
}
