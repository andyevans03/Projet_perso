using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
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

        public async Task<bool> UpdateAsync(UtilisateurDto utilisateur)
        {
            return await UtilisateurRepository.UpdateAsync(utilisateur);
        }
        public async Task<UtilisateurDto?> ChangerStatutAsync(int Id, StatutUtilisateurEnum nouveauStatut)
        {
            return await UtilisateurRepository.ChangerStatutAsync(Id, nouveauStatut);
        }

        //public async Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login)
        //{
        //    //return await this.UtilisateurRepository.AuthenticateUtilisateur(login);
        //}
    }
}
