using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public class TagService : ITagService
    {
        private readonly ITagRepository TagRepository;

        public TagService(ITagRepository TagRepository)
        {
            this.TagRepository = TagRepository;
        }

        public async Task<IEnumerable<TagDto>> GetAll()
        {

            return await this.TagRepository.GetAllAsync();
        }
        public async Task<TagDto?> GetById(int id)
        {
            return await this.TagRepository.GetByIdAsync(id);
        }

        public async Task<TagDto> Create(TagDto tagDto)
        {
            if (string.IsNullOrWhiteSpace(tagDto.Titre))
                throw new ArgumentException("Le titre du tag ne peut pas être vide.");

            return await this.TagRepository.CreateAsync(tagDto);
        }

        public async Task<bool> Update(int id, TagDto tagDto)
        {
            if (string.IsNullOrWhiteSpace(tagDto.Titre))
                throw new ArgumentException("Le titre du tag ne peut pas être vide.");

            return await this.TagRepository.UpdateAsync(id, tagDto);
        }

        public async Task<bool> Delete(int id)
        {
            return await this.TagRepository.DeleteAsync(id);
        }
    }
}
