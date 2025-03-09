using Microsoft.AspNetCore.Mvc;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface ICommentaireService
    {
        Task<IEnumerable<CommentaireDto>> GetAll();
        Task<ActionResult<IList<CommentaireDto>>> GetCommentaireBySortie(int id);
        Task<CommentaireDto> CreateCommentaire(CommentaireRequest commentaire);
        Task<CommentaireDto> ModifyCommentaire(int id, String contenu);
        Task<bool> DeleteCommentaire(int id);

        Task<IEnumerable<CommentaireDto>> GetCommentairesRecents();

    }
}
