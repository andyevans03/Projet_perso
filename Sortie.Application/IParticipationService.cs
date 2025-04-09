using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface IParticipationService
    {
        Task<IEnumerable<ParticipationDto>> GetAll();
        public Task<ParticipationDto> ReserverSortie(int IdSortie, int IdUtilisateur);

        public Task<bool> DecideParticipationSortie(int idSortie, int idUtilisateur, bool decision);


       
    }
}
