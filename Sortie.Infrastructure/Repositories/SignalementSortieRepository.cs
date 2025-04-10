using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;

namespace Sortie.Infrastructure.Repositories
{
    public class SignalementSortieRepository : RepositoryBase<SignalementSortieDto>, ISignalementSortieRepository
    {
        private readonly IMapper _mapper;

        public SignalementSortieRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<SignalementSortieDto>> GetAllAsync()
        {
            var SignalementSortieList = await _dbContext.SignalementSorties
                .Include(s=>s.IdUtilisateurNavigation)
                .Include(s=> s.IdSortieNavigation)
                .ToListAsync();

            var SignalementSortieEntityList = _mapper.Map<List<SignalementSortieDto>>(SignalementSortieList);

            return SignalementSortieEntityList;
        }

        public async Task<SignalementSortieDto> GetById(int id)
        {
            var signalementSortie = await _dbContext.SignalementSorties
                .Include(s => s.IdUtilisateurNavigation)
                .Include(s => s.IdSortieNavigation)
                .FirstOrDefaultAsync(x => x.Id == id);

            return _mapper.Map<SignalementSortieDto>(signalementSortie);
        }

       public async Task<SignalementSortieDto> Create(SignalementSortieDto signalementSortieDto)
        {
            if (signalementSortieDto == null)
            {
                throw new ArgumentNullException(nameof(signalementSortieDto));
            }

            // Vérifie si un signalement existe déjà pour cette combinaison utilisateur/sortie
            bool signalementExiste = await _dbContext.SignalementSorties
                .AnyAsync(s => s.IdUtilisateur == signalementSortieDto.IdUtilisateur 
                            && s.IdSortie == signalementSortieDto.IdSortie);

            if (signalementExiste)
            {
                throw new HttpRequestException("Un signalement existe déjà pour cet utilisateur et cette sortie", null, HttpStatusCode.Conflict);
            }

            // Applique les valeurs par défaut si non fournies
            signalementSortieDto.DateSignalement = DateTime.Now;
            signalementSortieDto.StatutSignalementSortie = StatutSignalementSortieEnum.EnAttente.ToFriendlyString();

            var entity = new SignalementSortie
            {
                Raison = signalementSortieDto.Raison,
                IdSortie = signalementSortieDto.IdSortie,
                IdUtilisateur = signalementSortieDto.IdUtilisateur,
                DateSignalement = signalementSortieDto.DateSignalement.Value,
                StatutSignalementSortie = signalementSortieDto.StatutSignalementSortie
            };

            _dbContext.SignalementSorties.Add(entity);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<SignalementSortieDto>(entity);
        }

        public async Task<SignalementSortieDto> UpdateSignalement(int id)
        {
            var signalementSortie = await _dbContext.SignalementSorties.FirstOrDefaultAsync(x => x.Id == id);
            if (signalementSortie == null)
            {
                return null;
            }
            signalementSortie.StatutSignalementSortie = StatutSignalementSortieEnum.Archive.ToFriendlyString();
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<SignalementSortieDto>(signalementSortie);

        }

        public async Task<SignalementSortieDto> DeleteSortie(int id)
        {
            var signalementSortie = await _dbContext.SignalementSorties
                .Include(s=> s.IdSortieNavigation)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (signalementSortie == null)
            {
                return null;
            }
 
            signalementSortie.IdSortieNavigation.StatutSortie = StatutSortieEnum.Refuse.ToFriendlyString();
            signalementSortie.StatutSignalementSortie = StatutSignalementSortieEnum.Resolu.ToFriendlyString();
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<SignalementSortieDto>(signalementSortie);

        }

    }
}
