using Sortie.Domain.Entities;
using Sortie.Domain.Models;

namespace Sortie.Application.Contracts
{
    public interface IUserRepository : IAsyncRepository<UtilisateurDto>
    {
        Task<IEnumerable<UtilisateurDto>> GetAllAsync();

        Task<UtilisateurDto> GetByEmail(string email);

        //Task<UserDto> AuthenticateUser(LoginEntity login);
    }
}