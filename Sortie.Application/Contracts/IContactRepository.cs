using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface IContactRepository : IAsyncRepository<ContactDTO>
    {
        Task<IEnumerable<ContactDTO>> GetAllAsync();

        public Task<ContactDTO> AddContact(ContactDTO contactDto);
    }
}
