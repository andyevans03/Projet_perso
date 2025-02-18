using AutoMapper;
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

    }
}
