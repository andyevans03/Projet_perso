using Microsoft.AspNetCore.Mvc;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface IUtilisateurService
    {
        Task<IEnumerable<UtilisateurDto>> GetAll();

        Task<UtilisateurDto> GetById(int id);


        Task<UtilisateurDto> GetByEmail(string email);

        Task<UtilisateurDto> ChangeMail(int id, string email);
        //Task<UtilisateurDto> BlockUser(int id); 

        Task<UtilisateurDto> AddUser(UtilisateurDto utilisateurdto);

        Task<UtilisateurDto> GetUserById(int id);


        Task<UtilisateurDto> ChangePassword(int id, string password);
        //Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login);

        Task<IList<UtilisateurDto>> GetModeratorsBySearch(string? search);

        Task<UtilisateurDto> BloquerUtilisateur(int id);

        Task<UtilisateurDto> DebloquerUtilisateur(int id);
    }
}
