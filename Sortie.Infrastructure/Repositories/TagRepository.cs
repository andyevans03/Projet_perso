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
    public class TagRepository : RepositoryBase<TagDto>, ITagRepository
    {
        private readonly IMapper _mapper;

        public TagRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<TagDto>> GetAllAsync()
        {
            var TagList = await _dbContext.Tags.ToListAsync();

            var TagEntityList = _mapper.Map<List<TagDto>>(TagList);

            return TagEntityList;
        }

        public async Task<TagDto?> GetByIdAsync(int id)
        {
            var tag = await _dbContext.Tags.FindAsync(id);
            return _mapper.Map<TagDto>(tag);
        }

        public async Task<TagDto> CreateAsync(TagDto tagDto)
        {
            var tagEntity = _mapper.Map<Tag>(tagDto);
            _dbContext.Tags.Add(tagEntity);
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<TagDto>(tagEntity);
        }

        public async Task<bool> UpdateAsync(int id, TagDto tagDto)
        {
            var tag = await _dbContext.Tags.FindAsync(id);
            if (tag == null) return false;

            tag.Titre = tagDto.Titre;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tag = await _dbContext.Tags.FindAsync(id);
            if (tag == null) return false;

            _dbContext.Tags.Remove(tag);
            await _dbContext.SaveChangesAsync();
            return true;
        }

    }
}
