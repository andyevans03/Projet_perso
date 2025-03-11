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

        public async Task<UtilisateurDto> ChangeMail(int id, string email)
        {
            return await this.UtilisateurRepository.ChangeMail(id, email);

        }

        public async Task<UtilisateurDto> GetUserById(int id)
        {
            return await this.UtilisateurRepository.GetUserById(id);
        }

        public async Task<UtilisateurDto> AddUser(UtilisateurDto utilisateurdto)
        {
            // Vérifier que tous les champs sont remplis, y compris Date de naissance, Genre et Image
            if (string.IsNullOrEmpty(utilisateurdto.Nom) || string.IsNullOrEmpty(utilisateurdto.Prenom) ||
                string.IsNullOrEmpty(utilisateurdto.Email) || string.IsNullOrEmpty(utilisateurdto.MotDePasse) ||
                 string.IsNullOrEmpty(utilisateurdto.Genre) || string.IsNullOrEmpty(utilisateurdto.ImageUrl))
            {
                throw new ArgumentException("Tous les champs doivent être remplis.");
            }

            // Vérifier si la date de naissance est "vide"
            if (utilisateurdto.DateDeNaissance == DateTime.MinValue)
            {
                throw new ArgumentException("La date de naissance est obligatoire.");
            }

            // Vérifier que la date de naissance est dans le passé
            if (utilisateurdto.DateDeNaissance >= DateTime.Now)
            {
                throw new ArgumentException("La date de naissance doit être dans le passé.");
            }

            if (await this.UtilisateurRepository.EmailExistsAsync(utilisateurdto.Email))
            {
                throw new Exception("Email déjà utilisé.");
            }

            // Vérifier que le nom commence par une majuscule
            if (!Char.IsUpper(utilisateurdto.Nom[0]))
            {
                throw new ArgumentException("Le nom doit commencer par une majuscule.");
            }

            if (!Char.IsUpper(utilisateurdto.Prenom[0]))
            {
                throw new ArgumentException("Le prénom doit commencer par une majuscule.");
            }

            // Vérifier que l'email contient un "@"
            if (!utilisateurdto.Email.Contains("@"))
            {
                throw new ArgumentException("L'email doit contenir un '@'.");
            }

            // Vérifier que le mot de passe contient des chiffres, des majuscules, et des caractères spéciaux
            if (!IsValidPassword(utilisateurdto.MotDePasse))
            {
                throw new ArgumentException("Le mot de passe doit contenir des chiffres, des majuscules, et des caractères spéciaux.");
            }


            var createdUser = await this.UtilisateurRepository.AddUtilisateur(utilisateurdto);

            return createdUser;
        }

        // Méthode pour valider le mot de passe
        private bool IsValidPassword(string motDePasse)
        {
            return motDePasse.Any(char.IsDigit) &&
                   motDePasse.Any(char.IsUpper) &&
                   motDePasse.Any(ch => !char.IsLetterOrDigit(ch));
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

        public async Task<UtilisateurDto> BloquerUtilisateur(int id)
        {
            return await this.UtilisateurRepository.BloquerUtilisateur(id);
        }

        public async Task<UtilisateurDto> DebloquerUtilisateur(int id)
        {
            return await this.UtilisateurRepository.DebloquerUtilisateur(id);
        }
    }
}
