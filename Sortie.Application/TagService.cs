using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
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
    }
}
