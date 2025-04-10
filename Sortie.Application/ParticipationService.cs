using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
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

        public async Task<bool> DecideParticipationSortie(int idSortie, int idUtilisateur, bool decision)
        {
            return await this.ParticipationRepository.DecideParticipationSortie(idSortie, idUtilisateur, decision);
        }

        public async Task<IEnumerable<ParticipationDto>> GetAll()
        {

            return await this.ParticipationRepository.GetAllAsync();
        }

        public async Task<ParticipationDto> ReserverSortie(int IdSortie, int IdUtilisateur)
        {
            var participation = new ParticipationDto
            {
                IdSortie = IdSortie,
                IdUtilisateur = IdUtilisateur,
                DateParticipation = DateTime.Now,
                StatutParticipation = "Validé"
            };

            return await this.ParticipationRepository.AddParticipation(participation);
        }
       
    }
}
