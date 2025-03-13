using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface IContactService
    {
        Task<IEnumerable<ContactDTO>> GetAll();
        Task<ContactDTO> Contacter(ContactDTO contactDTO);
    }
}
