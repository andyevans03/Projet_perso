using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Domain.Enums;

namespace Sortie.Application.Contracts
{
    public interface IUtilisateurRepository : IAsyncRepository<UtilisateurDto>
    {
        Task<IEnumerable<UtilisateurDto>> GetAllAsync();

        Task<UtilisateurDto> GetById(int id);


        Task<UtilisateurDto> GetByEmail(string email);

        Task<bool> ArchiverUtilisateur(int id);

        Task<bool> UpdateAsync(UtilisateurDto utililisateur);
        //Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login);
    }
}