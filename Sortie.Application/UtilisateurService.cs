using Microsoft.EntityFrameworkCore;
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
    public class UtilisateurService : IUtilisateurService
    {
        private readonly IUtilisateurRepository UtilisateurRepository;

        public UtilisateurService(IUtilisateurRepository UtilisateurRepository)
        {
            this.UtilisateurRepository = UtilisateurRepository;
        }

        public async Task<IEnumerable<UtilisateurDto>> GetAll()
        {

            return await this.UtilisateurRepository.GetAllAsync();
        }

        public async Task<UtilisateurDto> GetById(int id)
        {
            return await this.UtilisateurRepository.GetById(id);
        }
        
        public async Task<UtilisateurDto> GetByEmail(string email)
        {
            return await this.UtilisateurRepository.GetByEmail(email);
        }
        
        public async Task<UtilisateurDto> ChangeMail(int id,string email)
        {
            return await this.UtilisateurRepository.ChangeMail(id,email);

        }

        public async Task<UtilisateurDto> ChangePassword(int id, string password)
        {
            return await this.UtilisateurRepository.ChangePassword(id, password);
        }

        //public async Task<UtilisateurDto> BlockUser(int id)
        //{
        //  return await this.UtilisateurRepository.BlockUser(id);
        //}
        //public async Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login)
        //{
        //    //return await this.UtilisateurRepository.AuthenticateUtilisateur(login);
        //}


        /// Recherche des modérateurs par nom ou prénom.
        /// Accessible uniquement aux administrateurs.
        public async Task<IList<UtilisateurDto>> GetModeratorsBySearch(string? search)
        {
            return await this.UtilisateurRepository.GetModeratorsBySearch(search);
        }
    }
}
