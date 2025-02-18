using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ISignalementCommentaireRepository : IAsyncRepository<SignalementCommentaireDto>
    {
        Task<IEnumerable<SignalementCommentaireDto>> GetAllAsync();

        // Task<SignalementCommentaireDto> GetById(int id);


    }
}