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
using System.Net;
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


        public async Task<SignalementCommentaireDto> Create(SignalementCommentaireDto signalementCommentaireDto)
        {
            if (signalementCommentaireDto == null)
            {
                throw new ArgumentNullException(nameof(signalementCommentaireDto));
            }

            // Vérifie si un signalement existe déjà pour cette combinaison utilisateur/commentaire
            bool signalementExiste = await _dbContext.SignalementCommentaires
                .AnyAsync(s => s.IdUtilisateur == signalementCommentaireDto.IdUtilisateur 
                            && s.IdCommentaire == signalementCommentaireDto.IdCommentaire);

            if (signalementExiste)
            {
                throw new HttpRequestException("Vous avez déjà signalé ce commentaire.", null, HttpStatusCode.Conflict);
            }

            // Applique les valeurs par défaut si non fournies
            signalementCommentaireDto.Date = DateTime.Now;
            signalementCommentaireDto.StatutSignalementCommentaire = StatutSignalementSortieEnum.EnAttente.ToFriendlyString();

            var entity = new SignalementCommentaire
            {
                Raison = signalementCommentaireDto.Raison,
                IdCommentaire = signalementCommentaireDto.IdCommentaire,
                IdUtilisateur = signalementCommentaireDto.IdUtilisateur,
                Date = signalementCommentaireDto.Date.Value,
                StatutSignalementCommentaire = signalementCommentaireDto.StatutSignalementCommentaire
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
