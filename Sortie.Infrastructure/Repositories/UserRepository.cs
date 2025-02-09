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
    public class UserRepository : RepositoryBase<UtilisateurDto>, IUserRepository
    {
        private readonly IMapper _mapper;

        public UserRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<UtilisateurDto>> GetAllAsync()
        {
            var userList = await _dbContext.Utilisateurs.ToListAsync();

            var UserEntityList = _mapper.Map<List<UtilisateurDto>>(userList);

            return UserEntityList;
        }

        public async Task<UtilisateurDto> GetByEmail(string email)
        {
            var user = await _dbContext.Utilisateurs.FirstOrDefaultAsync(x => x.Email == email);
            return _mapper.Map<UtilisateurDto>(user);
        }

        //public async Task<UserDto> AuthenticateUser(LoginEntity login)
        //{
        //    //var user = await _dbContext.Utilisateurs
        //    //    //.Include(u => u.IdRoleNavigation)
        //    //    //.Include(u => u.IdDepartementNavigation)
        //    //    .FirstOrDefaultAsync(u => u.Email == login.Email && u.Password == login.Password);

        //    //return _mapper.Map<UserDto>(user);
        //}

    }
}
