using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface IParticipationRepository : IAsyncRepository<ParticipationDto>
    {
        Task<IEnumerable<ParticipationDto>> GetAllAsync();

        public Task<ParticipationDto> AddParticipation(ParticipationDto participationDto);

        Task<bool> DecideParticipationSortie(int idSortie, int idUtilisateur, bool decision);


    }
}