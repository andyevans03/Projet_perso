using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Infrastructure.Repositories
{
    public class SignalementCommentaireRepository : RepositoryBase<SignalementCommentaireDto>, ISignalementCommentaireRepository
    {
        private readonly IMapper _mapper;

        public SignalementCommentaireRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<SignalementCommentaireDto>> GetAllAsync()
        {
            var SignalementCommentaireList = await _dbContext.SignalementCommentaires
                .Include(s=> s.IdCommentaireNavigation)
                .Include(s=> s.IdUtilisateurNavigation)
                .ToListAsync();

            var SignalementCommentaireEntityList = _mapper.Map<List<SignalementCommentaireDto>>(SignalementCommentaireList);

            return SignalementCommentaireEntityList;
        }

        public async Task<SignalementCommentaireDto> GetById(int id)
        {
            var signalementCom = await _dbContext.SignalementCommentaires
                .Where(x => x.Id == id)
                .Include(s=> s.IdCommentaireNavigation)
                .Include(s=> s.IdUtilisateurNavigation)
                .FirstOrDefaultAsync();
            
            return _mapper.Map<SignalementCommentaireDto>(signalementCom);
        }


        public async Task<SignalementCommentaireDto> Create(SignalementCommentaireDto signalemenCommentaireDto)
        {
        if (signalemenCommentaireDto == null)
        {
            throw new ArgumentNullException(nameof(signalemenCommentaireDto));
        }

        // Applique les valeurs par défaut si non fournies
        signalemenCommentaireDto.Date = DateTime.Now;
        signalemenCommentaireDto.StatutSignalementCommentaire = StatutSignalementSortieEnum.EnAttente.ToFriendlyString();

        var entity = new SignalementCommentaire
        {
            Raison = signalemenCommentaireDto.Raison,
            IdCommentaire = signalemenCommentaireDto.IdCommentaire,
            IdUtilisateur = signalemenCommentaireDto.IdUtilisateur,
            Date = signalemenCommentaireDto.Date.Value,
            StatutSignalementCommentaire = signalemenCommentaireDto.StatutSignalementCommentaire
        };

        _dbContext.SignalementCommentaires.Add(entity);
        await _dbContext.SaveChangesAsync();

        return _mapper.Map<SignalementCommentaireDto>(entity);
    }

        public async Task<SignalementCommentaireDto> UpdateSignalement(int id,String statut)
        {
            var signalementCom = await _dbContext.SignalementCommentaires.FirstOrDefaultAsync(x=>x.Id == id);
            if (signalementCom == null)
            {
                return null;
            }
            signalementCom.StatutSignalementCommentaire = statut;
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<SignalementCommentaireDto>(signalementCom);
        }

        public async Task<SignalementCommentaireDto> UpdateCommentaire(int id,String content)
        {
            var signalement = await _dbContext.SignalementCommentaires
                .Include(s=>s.IdCommentaireNavigation)
                .FirstOrDefaultAsync(x=>x.Id == id);

            if(signalement == null)
            {
                return null;
            }

            signalement.IdCommentaireNavigation.Contenu = content;
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<SignalementCommentaireDto>(signalement);
        }
    }
}
