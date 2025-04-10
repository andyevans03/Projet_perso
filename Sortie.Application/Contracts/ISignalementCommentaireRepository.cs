using Microsoft.AspNetCore.Mvc;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ISignalementCommentaireRepository : IAsyncRepository<SignalementCommentaireDto>
    {
        Task<IEnumerable<SignalementCommentaireDto>> GetAllAsync();

        Task<SignalementCommentaireDto> GetById(int id);

        Task<SignalementCommentaireDto> Create(SignalementCommentaireDto signalementSortieDto);


        Task<SignalementCommentaireDto> UpdateSignalement(int id, String statut);

        Task<SignalementCommentaireDto> UpdateCommentaire(int id, String content);


    }
}