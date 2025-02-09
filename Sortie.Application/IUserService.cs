using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface IUserService
    {
        Task<IEnumerable<UtilisateurDto>> GetAll();

        Task<UtilisateurDto> GetByEmail(string email);

        //Task<UserDto> AuthenticateUser(LoginEntity login);
    }
}
