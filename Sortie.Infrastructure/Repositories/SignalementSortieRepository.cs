using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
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
            var SignalementSortieList = await _dbContext.SignalementSorties.ToListAsync();

            var SignalementSortieEntityList = _mapper.Map<List<SignalementSortieDto>>(SignalementSortieList);

            return SignalementSortieEntityList;
        }
    }
}
