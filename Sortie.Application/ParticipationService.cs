using Sortie.Application.Contracts;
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
    public class ParticipationService : IParticipationService
    {
        private readonly IParticipationRepository ParticipationRepository;

        public ParticipationService(IParticipationRepository ParticipationRepository)
        {
            this.ParticipationRepository = ParticipationRepository;
        }

        public async Task<IEnumerable<ParticipationDto>> GetAll()
        {

            return await this.ParticipationRepository.GetAllAsync();
        }
    }
}
