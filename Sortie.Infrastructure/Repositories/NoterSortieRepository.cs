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
    public class NoterSortieRepository : RepositoryBase<NoterSortieDto>, INoterSortieRepository
    {
        private readonly IMapper _mapper;

        public NoterSortieRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<NoterSortieDto>> GetAllAsync()
        {
            var NoterSortieList = await _dbContext.NoterSorties.ToListAsync();

            var NoterSortieEntityList = _mapper.Map<List<NoterSortieDto>>(NoterSortieList);

            return NoterSortieEntityList;
        }

    }
}
