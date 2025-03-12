using Microsoft.AspNetCore.Mvc;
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
    public class CommentaireService : ICommentaireService
    {
        private readonly ICommentaireRepository CommentaireRepository;

        public CommentaireService(ICommentaireRepository CommentaireRepository)
        {
            this.CommentaireRepository = CommentaireRepository;
        }

        public async Task<IEnumerable<CommentaireDto>> GetAll()
        {
            return await this.CommentaireRepository.GetAllAsync();
        }

        public Task<CommentaireDto> CreateCommentaire(CommentaireRequest commentaire)
        {
            return this.CommentaireRepository.CreateCommentaire(commentaire);
        }

        public Task<bool> DeleteCommentaire(int id)
        {
            return this.CommentaireRepository.DeleteCommentaire(id);
        }

        public Task<CommentaireDto> ModifyCommentaire(int id, string contenu)
        {
            return this.CommentaireRepository.ModifyCommentaire(id, contenu);
        }

        public Task<ActionResult<IList<CommentaireDto>>> GetCommentaireBySortie(int id)
        {
            return this.CommentaireRepository.GetCommentaireBySortie(id);
            
        }

        public Task<IEnumerable<CommentaireDto>> GetCommentairesRecents()
        {
            return this.CommentaireRepository.GetCommentairesRecents();

        }
    }
}
