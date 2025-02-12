using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;

namespace Sortie.Application.Contracts
{
    public interface IParticipationRepository : IAsyncRepository<ParticipationDto>
    {
        Task<IEnumerable<ParticipationDto>> GetAllAsync();

    }
}