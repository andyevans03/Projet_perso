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
    public class SignalementCommentaireService : ISignalementCommentaireService
    {
        private readonly ISignalementCommentaireRepository SignalementCommentaireRepository;

        public SignalementCommentaireService(ISignalementCommentaireRepository SignalementCommentaireRepository)
        {
            this.SignalementCommentaireRepository = SignalementCommentaireRepository;
        }

        public async Task<IEnumerable<SignalementCommentaireDto>> GetAll()
        {

            return await this.SignalementCommentaireRepository.GetAllAsync();
        }

        public async Task<SignalementCommentaireDto> GetById(int id)
        {
            return await this.SignalementCommentaireRepository.GetById(id);
        }

        public async Task<SignalementCommentaireDto> Create(SignalementCommentaireDto s)
        {
            return await this.SignalementCommentaireRepository.Create(s);
        }

        public async Task<SignalementCommentaireDto> UpdateSignalement(int id, String statut)
        {
            return await this.SignalementCommentaireRepository.UpdateSignalement(id, statut);
        }

        public async Task<SignalementCommentaireDto> UpdateCommentaire(int id, String content)
        {
            return await this.SignalementCommentaireRepository.UpdateCommentaire(id, content);
        }
    }
}
