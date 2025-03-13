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
    public class ContactRepository : RepositoryBase<ContactDTO>, IContactRepository
    {
        private readonly IMapper _mapper;

        public ContactRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<ContactDTO>> GetAllAsync()
        {
            var contactList = await _dbContext.Contacts.ToListAsync();
            var contactDtoList = _mapper.Map<List<ContactDTO>>(contactList);
            return contactDtoList;
        }

        /*
        public async Task<ContactDTO?> GetByIdAsync(int id)
        {
            var contact = await _dbContext.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            return contact != null ? _mapper.Map<ContactDTO>(contact) : null;
        }
        */
        public async Task<ContactDTO> AddContact(ContactDTO contactDto)
        {
            if (contactDto == null)
            {
                throw new ArgumentNullException(nameof(contactDto), "ContactDto ne peut pas être null.");
            }

            var contactEntity = _mapper.Map<Contact>(contactDto);

            _dbContext.Contacts.Add(contactEntity);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<ContactDTO>(contactEntity);
        }
        /*
        public async Task<ContactDTO?> UpdateAsync(int id, ContactDTO contactDto)
        {
            var existingContact = await _dbContext.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (existingContact == null)
            {
                return null;
            }

            _mapper.Map(contactDto, existingContact);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<ContactDTO>(existingContact);
        }*/
        /*
        public async Task<bool> DeleteAsync(int id)
        {
            var existingContact = await _dbContext.Contacts.FirstOrDefaultAsync(c => c.Id == id);
            if (existingContact == null)
            {
                return false;
            }

            _dbContext.Contacts.Remove(existingContact);
            await _dbContext.SaveChangesAsync();

            return true;
        }*/
    }
}
