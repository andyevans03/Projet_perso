using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface ICommentaireRepository : IAsyncRepository<CommentaireDto>
    {
        Task<IEnumerable<CommentaireDto>> GetAllAsync();

    }
}