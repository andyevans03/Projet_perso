using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public class UserService : IUserService
    {
        private readonly IUserRepository UserRepository;

        public UserService(IUserRepository UserRepository)
        {
            this.UserRepository = UserRepository;
        }

        public async Task<IEnumerable<UtilisateurDto>> GetAll()
        {

            return await this.UserRepository.GetAllAsync();
        }

        public async Task<UtilisateurDto> GetByEmail(string email)
        {
            return await this.UserRepository.GetByEmail(email);
        }

        //public async Task<UserDto> AuthenticateUser(LoginEntity login)
        //{
        //    //return await this.UserRepository.AuthenticateUser(login);
        //}
    }
}
