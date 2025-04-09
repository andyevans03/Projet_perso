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
    public class ParticipationRepository : RepositoryBase<ParticipationDto>, IParticipationRepository
    {
        private readonly IMapper _mapper;

        public ParticipationRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<ParticipationDto>> GetAllAsync()
        {
            var ParticipationList = await _dbContext.Participations.ToListAsync();

            var ParticipationEntityList = _mapper.Map<List<ParticipationDto>>(ParticipationList);

            return ParticipationEntityList;
        }

        public async Task<ParticipationDto> AddParticipation(ParticipationDto participationDto)
        {
            var participation = _mapper.Map<Participation>(participationDto);

            _dbContext.Participations.Add(participation);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<ParticipationDto>(participation);
        }

        public async Task<bool> DecideParticipationSortie(int idSortie, int idUtilisateur, bool decision)
        {
            var participation = await _dbContext.Participations
            .FirstOrDefaultAsync(s => s.IdSortie == idSortie && s.IdUtilisateur == idUtilisateur);

            if (participation == null)
            {
                return false;
            }

            if (decision)
            {
                participation.StatutParticipation = "Validé";
            }
            else
            {
                participation.StatutParticipation = "Refusé";
            }


            await _dbContext.SaveChangesAsync();

            return true;
        }

       
    }
}
