using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository contactRepository;

        public ContactService(IContactRepository contactRepository)
        {
            this.contactRepository = contactRepository;
        }

        public async Task<IEnumerable<ContactDTO>> GetAll()
        {
            return await this.contactRepository.GetAllAsync();
        }

        public async Task<ContactDTO> Contacter(ContactDTO contactDTO)
        {
            var contact = new ContactDTO
            {
                Nom = contactDTO.Nom,
                Prenom = contactDTO.Prenom,
                AdresseMail= contactDTO.AdresseMail,
                Telephone= contactDTO.Telephone,
                DateCreation = DateTime.Now
            };

            return await this.contactRepository.AddContact(contact);
        }
    }
}
