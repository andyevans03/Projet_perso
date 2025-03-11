using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Application.Dtos;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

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


        public async Task<bool> UpdateUser(UpdateUtilisateurDto utilisateurDto)
        {
            var utilisateur = await this.UtilisateurRepository.GetById(utilisateurDto.Id);
            if (utilisateur == null)
            {
                throw new KeyNotFoundException("Utilisateur non trouvé.");
            }

            // Vérification que le nom et le prénom commencent par une majuscule
            utilisateurDto.Nom = FormatName(utilisateurDto.Nom);
            utilisateurDto.Prenom = FormatName(utilisateurDto.Prenom);

            // Mise à jour de l'utilisateur
            utilisateur.Nom = utilisateurDto.Nom;
            utilisateur.Prenom = utilisateurDto.Prenom;
            utilisateur.Longitude = utilisateurDto.Longitude;
            utilisateur.Latitude = utilisateurDto.Latitude;
            utilisateur.GooglePlaceId = utilisateurDto.GooglePlaceId;
            utilisateur.DateDeNaissance = utilisateurDto.DateDeNaissance;
            utilisateur.DateMaj = DateTime.UtcNow;
            utilisateur.ImageUrl = utilisateurDto.ImageUrl;
            utilisateur.Genre = utilisateurDto.Genre;

            await this.UtilisateurRepository.UpdateUser(utilisateur);
            return true;
        }

        private string FormatName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return name;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name.ToLower());
        }

        public async Task<UtilisateurDto> ChangePassword(int id, string password)
        {
            return await this.UtilisateurRepository.ChangePassword(id, password);
        }

        //public async Task<UtilisateurDto> BlockUser(int id)
        //{
        //  return await this.UtilisateurRepository.BlockUser(id);
        //}


        public async Task<bool> ArchiverUtilisateur(int id)
        {
            return await UtilisateurRepository.ArchiverUtilisateur(id);
        }




        public async Task<UtilisateurDto> ChangeMail(int id, string email)
        {
            return await this.UtilisateurRepository.ChangeMail(id, email);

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


        public async Task<bool> UpdateUser(UpdateUtilisateurDto utilisateurDto)
        {
            var utilisateur = await this.UtilisateurRepository.GetById(utilisateurDto.Id);
            if (utilisateur == null)
            {
                throw new KeyNotFoundException("Utilisateur non trouvé.");
            }

            // Vérification que le nom et le prénom commencent par une majuscule
            utilisateurDto.Nom = FormatName(utilisateurDto.Nom);
            utilisateurDto.Prenom = FormatName(utilisateurDto.Prenom);

            // Mise à jour de l'utilisateur
            utilisateur.Nom = utilisateurDto.Nom;
            utilisateur.Prenom = utilisateurDto.Prenom;
            utilisateur.Longitude = utilisateurDto.Longitude;
            utilisateur.Latitude = utilisateurDto.Latitude;
            utilisateur.GooglePlaceId = utilisateurDto.GooglePlaceId;
            utilisateur.DateDeNaissance = utilisateurDto.DateDeNaissance;
            utilisateur.DateMaj = DateTime.UtcNow;
            utilisateur.ImageUrl = utilisateurDto.ImageUrl;
            utilisateur.Genre = utilisateurDto.Genre;

            await this.UtilisateurRepository.UpdateUser(utilisateur);
            return true;
        }

        private string FormatName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return name;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name.ToLower());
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

        public async Task<IEnumerable<UtilisateurDto>> GetModerators()
        {
            return await UtilisateurRepository.GetModerators();
        }

        public async Task<UtilisateurDto?> GetModeratorById(int id)
        {
            return await this.UtilisateurRepository.GetModeratorById(id);
        }


        public async Task<bool> UpdateModerator(int id, UtilisateurDto updatedModerator)
        {
            var existingModerator = await this.UtilisateurRepository.GetModeratorById(id);

            if (existingModerator == null)
            {
                return false; // Not found
            }

            // Update only the necessary fields
            existingModerator.Nom = updatedModerator.Nom;
            existingModerator.Prenom = updatedModerator.Prenom;
            existingModerator.Email = updatedModerator.Email;
            existingModerator.StatutUtilisateur = "Modérateur"; // Ensure it's still a moderator

            return await this.UtilisateurRepository.UpdateAsync(existingModerator);
        }


        public async Task<bool> DeleteModerator(int id)
        {
            var moderator = await this.UtilisateurRepository.GetModeratorById(id);

            if (moderator == null)
            {
                return false; // Not found
            }

            return await this.UtilisateurRepository.DeleteAsync(id);
        }

        // permet de gérer le filtre des modérateurs par date d'embauche 
        public async Task<IList<UtilisateurDto>> FilterModeratorsByDate(DateTime dateEmbaucheMin, DateTime dateEmbaucheMax)
        {
            return await this.UtilisateurRepository.FilterModeratorsByDate(dateEmbaucheMin, dateEmbaucheMax);
        }
    }
}
