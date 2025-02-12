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
    }
}
