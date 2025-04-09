using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Sortie.Domain.Models;

namespace Sortie.Application
{
    public interface ISignalementCommentaireService
    {
        Task<IEnumerable<SignalementCommentaireDto>> GetAll();

        Task<SignalementCommentaireDto> GetById(int id);

        Task<SignalementCommentaireDto> Create(SignalementCommentaireDto signalementSortieDto);


        Task<SignalementCommentaireDto> UpdateSignalement(int id, String statut);

        Task<SignalementCommentaireDto> UpdateCommentaire(int id, String content);
        
    }
}
