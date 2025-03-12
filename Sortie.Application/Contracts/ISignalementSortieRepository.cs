using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ISignalementSortieRepository : IAsyncRepository<SignalementSortieDto>
    {
        Task<IEnumerable<SignalementSortieDto>> GetAllAsync();

        Task<SignalementSortieDto> GetById(int id);

        Task<SignalementSortieDto> Create(SignalementSortieDto signalementSortieDto);

        Task<SignalementSortieDto> UpdateSignalement(int id, String statut);

        Task<SignalementSortieDto> DeleteSortie(int id);

    }
}
