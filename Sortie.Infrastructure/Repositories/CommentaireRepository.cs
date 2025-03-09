using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Infrastructure.Repositories
{
    public class CommentaireRepository : RepositoryBase<CommentaireDto>, ICommentaireRepository
    {
        private readonly IMapper _mapper;

        public CommentaireRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<CommentaireDto>> GetAllAsync()
        {
            var CommentaireList = await _dbContext.Commentaires
            .Include(s => s.SignalementCommentaires)
            .ToListAsync();

            var CommentaireEntityList = _mapper.Map<List<CommentaireDto>>(CommentaireList);

            return CommentaireEntityList;
        }

        public async Task<CommentaireDto> CreateCommentaire(CommentaireDto commentaire)
        {
                var nouveauCommentaire = new Commentaire
                {
                    Contenu = commentaire.Contenu,
                    DateCreation = DateTime.UtcNow,
                    IdUtilisateur = commentaire.IdUtilisateur,
                    IdSortie = commentaire.IdSortie,
                };

                _dbContext.Commentaires.Add(nouveauCommentaire);
                await _dbContext.SaveChangesAsync();

                return new CommentaireDto
                {
                    Id = commentaire.Id,
                    Contenu = commentaire.Contenu,
                    DateCreation = commentaire.DateCreation,
                    IdUtilisateur = commentaire.IdUtilisateur,
                    IdSortie = commentaire.IdSortie
                };
        }

        public async Task<CommentaireDto> ModifyCommentaire(int id, string contenu)
        {
                var commentaire = await _dbContext.Commentaires.FindAsync(id);
                if (commentaire == null)
                {
                    return null;
                }

                commentaire.Contenu = contenu;
                await _dbContext.SaveChangesAsync();

                return new CommentaireDto
                {
                    Id = commentaire.Id,
                    Contenu = commentaire.Contenu,
                    DateCreation = commentaire.DateCreation,
                    IdUtilisateur = commentaire.IdUtilisateur,
                    IdSortie = commentaire.IdSortie
                };
        }

        public async Task<bool> DeleteCommentaire(int id)
        {
            var commentaire = await _dbContext.Commentaires.FindAsync(id);
            if (commentaire == null)
            {
                return false;
            }

            _dbContext.Commentaires.Remove(commentaire);
            await _dbContext.SaveChangesAsync();
            return true; 
        }

        public async Task<ActionResult<IList<CommentaireDto>>> GetCommentaireBySortie(int id)
        {
            var commentaires = await _dbContext.Commentaires
            .Where(c =>c.IdSortie == id)
            .Include(c => c.IdSortieNavigation)
            .Include(c => c.IdUtilisateurNavigation)
            .ToListAsync();

            var CommentaireEntityList = _mapper.Map<List<CommentaireDto>>(commentaires);
            return CommentaireEntityList;
        }

        public async Task<IEnumerable<CommentaireDto>> GetCommentairesRecents()
        {

            var commentaires = await _dbContext.Commentaires
                .OrderByDescending(s => s.DateCreation)
                .Include(s => s.IdUtilisateurNavigation)
                .Include(s=> s.IdSortieNavigation)
                .ToListAsync();

            return _mapper.Map<List<CommentaireDto>>(commentaires);
        }
    }
}
