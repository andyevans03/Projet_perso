using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;

namespace Sortie.Application
{
    public interface ISignalementCommentaireService
    {
        Task<IEnumerable<SignalementCommentaireDto>> GetAll();
    }
}
