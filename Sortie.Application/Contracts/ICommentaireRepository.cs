using Microsoft.AspNetCore.Mvc;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ICommentaireRepository : IAsyncRepository<CommentaireDto>
    {
        Task<IEnumerable<CommentaireDto>> GetAllAsync();

        Task<ActionResult<IList<CommentaireDto>>> GetCommentaireBySortie(int id);
        Task<CommentaireDto> CreateCommentaire(CommentaireRequest commentaire);
        Task<CommentaireDto> ModifyCommentaire(int id, String contenu);
        Task<bool> DeleteCommentaire(int id);

        Task<IEnumerable<CommentaireDto>> GetCommentairesRecents();

    }
}