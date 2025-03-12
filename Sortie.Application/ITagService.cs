using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface ITagService
    {
        Task<IEnumerable<TagDto>> GetAll();
        Task<TagDto?> GetById(int id);
        Task<TagDto> Create(TagDto tagDto);
        Task<bool> Update(int id, TagDto tagDto);
        Task<bool> Delete(int id);
    }
}
