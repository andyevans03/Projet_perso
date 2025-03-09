using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface IUtilisateurRepository : IAsyncRepository<UtilisateurDto>
    {
        Task<IEnumerable<UtilisateurDto>> GetAllAsync();

        Task<UtilisateurDto> GetById(int id);


        Task<UtilisateurDto> GetByEmail(string email);

        Task<UtilisateurDto> ChangeMail(int id,string email);
        //Task<UtilisateurDto> BlockUser(int id);

        Task<UtilisateurDto> ChangePassword(int id, string password);

        //Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login);

        Task<IList<UtilisateurDto>> GetModeratorsBySearch(string? search);

    }
}