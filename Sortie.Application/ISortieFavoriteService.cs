using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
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



        // Task<SortieFavoriteDto> GetById(int id);


    }
}
