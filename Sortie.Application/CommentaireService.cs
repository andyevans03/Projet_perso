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
    }
}
