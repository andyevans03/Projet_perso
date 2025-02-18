using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Models;

namespace Sortie.Application
{
    public interface ISignalementCommentaireService
    {
        Task<IEnumerable<SignalementCommentaireDto>> GetAll();
    }
}
