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
<<<<<<< HEAD
using Google.Apis.Auth;

=======
using System.Data;
using Microsoft.AspNetCore.Identity;
>>>>>>> 124-statistiques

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



        public async Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login)
        {
            return await this.UtilisateurRepository.AuthenticateUtilisateur(login);
        }

        public async Task<UtilisateurDto> ChangeMail(int id, string email)
        {
            return await this.UtilisateurRepository.ChangeMail(id, email);

        }

        // Méthode pour créer un utilisateur
        public async Task<UtilisateurDto> CreateFromGoogleAsync(GoogleJsonWebSignature.Payload payload)
        {
            // Appeler la méthode du repository pour créer l'utilisateur à partir de Google
            var utilisateurDto = await this.UtilisateurRepository.CreateFromGoogleAsync(payload);
            return utilisateurDto;
        }

        public async Task<bool> AddUser(CreationUtilisateurDto utilisateurdto)
        {

            try
            {

                // Vérification des champs nécessaires
                if (string.IsNullOrEmpty(utilisateurdto.Nom) || string.IsNullOrEmpty(utilisateurdto.Prenom) ||
                string.IsNullOrEmpty(utilisateurdto.Email) || string.IsNullOrEmpty(utilisateurdto.MotDePasse) ||
                string.IsNullOrEmpty(utilisateurdto.Genre))
                {
                    throw new ArgumentException("Tous les champs avec (*) doivent être remplis.");
                }

                // Validation de la date de naissance
                if (utilisateurdto.DateDeNaissance == DateTime.MinValue)
                {
                    throw new ArgumentException("La date de naissance est obligatoire.");
                }

                // Vérifier que la date de naissance est dans le passé
                if (utilisateurdto.DateDeNaissance >= DateTime.Now)
                {
                    throw new ArgumentException("La date de naissance doit être dans le passé.");
                }

                // Vérifier si l'email existe déjà
                if (await this.UtilisateurRepository.EmailExistsAsync(utilisateurdto.Email))
                {
                    throw new Exception("Email déjà utilisé.");
                }

                // Vérification des majuscules dans le nom et prénom
                if (string.IsNullOrEmpty(utilisateurdto.Nom) || !Char.IsUpper(utilisateurdto.Nom[0]))
                {
                    throw new ArgumentException("Le nom doit commencer par une majuscule.");
                }


                if (string.IsNullOrEmpty(utilisateurdto.Prenom) || !Char.IsUpper(utilisateurdto.Prenom[0]))
                {
                    throw new ArgumentException("Le prénom doit commencer par une majuscule.");
                }

                // Validation de l'email
                if (!utilisateurdto.Email.Contains("@"))
                {
                    throw new ArgumentException("L'email doit contenir un '@'.");
                }

                // Validation du mot de passe
                if (!IsValidPassword(utilisateurdto.MotDePasse))
                {
                    throw new ArgumentException("Le mot de passe doit contenir des chiffres, des majuscules, et des caractères spéciaux.");
                }

                utilisateurdto.DateCreation = DateTime.UtcNow;
                // Création du DTO Utilisateur
                var utilisateurDto = new UtilisateurDto
                {
                    Nom = utilisateurdto.Nom,
                    Prenom = utilisateurdto.Prenom,
                    Email = utilisateurdto.Email,
                    MotDePasse = utilisateurdto.MotDePasse,
                    DateDeNaissance = utilisateurdto.DateDeNaissance,
                    GooglePlaceId = utilisateurdto.GooglePlaceId,
                    DateCreation = utilisateurdto.DateCreation,
                    Telephone = utilisateurdto.Telephone,
                    CP = utilisateurdto.CP,
                    AdressePostale = utilisateurdto.AdressePostale,
                    ImageUrl = utilisateurdto.ImageUrl,
                    Genre = utilisateurdto.Genre
                };

                // Ajouter l'utilisateur dans le repository
                var createdUser = await this.UtilisateurRepository.AddUtilisateur(utilisateurDto);

                // Si l'utilisateur a bien été créé, retourner true
                return createdUser;
            }
            catch (ArgumentException ex)
            {
                // Log exception et retourner un message d'erreur
                throw new ApplicationException(ex.Message);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("L'email existe déjà!");
            }
        }

        // Méthode pour valider le mot de passe
        private bool IsValidPassword(string motDePasse)
        {
            return motDePasse.Any(char.IsDigit) &&
                   motDePasse.Any(char.IsUpper) &&
                   motDePasse.Any(ch => !char.IsLetterOrDigit(ch));
        }


        public async Task<bool> UpdateUtilisateur(int id, UpdateUtilisateurDto updateDto)
        {
            try
            {
                // Vérifier que la date de naissance est dans le passé
                if (updateDto.DateDeNaissance >= DateTime.Now)
                {
                    throw new ArgumentException("La date de naissance doit être dans le passé.");
                }



                // Vérifier si l'utilisateur existe
                var utilisateurExiste = await this.UtilisateurRepository.GetById(id);
                if (utilisateurExiste == null)
                {
                    return false;
                }

                utilisateurExiste.Nom = string.IsNullOrEmpty(updateDto.Nom) ? utilisateurExiste.Nom : updateDto.Nom;
                utilisateurExiste.Prenom = string.IsNullOrEmpty(updateDto.Prenom) ? utilisateurExiste.Prenom : updateDto.Prenom;
                utilisateurExiste.Genre = string.IsNullOrEmpty(updateDto.Genre) ? utilisateurExiste.Genre : updateDto.Genre;
                utilisateurExiste.DateDeNaissance = updateDto.DateDeNaissance == default(DateTime) ? utilisateurExiste.DateDeNaissance : updateDto.DateDeNaissance;
                utilisateurExiste.Latitude = updateDto.Latitude == 0 ? utilisateurExiste.Latitude : updateDto.Latitude;
                utilisateurExiste.Longitude = updateDto.Longitude == 0 ? utilisateurExiste.Longitude : updateDto.Longitude;
                utilisateurExiste.GooglePlaceId = string.IsNullOrEmpty(updateDto.GooglePlaceId) ? utilisateurExiste.GooglePlaceId : updateDto.GooglePlaceId;
                utilisateurExiste.Telephone = string.IsNullOrEmpty(updateDto.Telephone) ? utilisateurExiste.Telephone : updateDto.Telephone;
                utilisateurExiste.AdressePostale = string.IsNullOrEmpty(updateDto.AdressePostale) ? utilisateurExiste.AdressePostale : updateDto.AdressePostale;
                utilisateurExiste.CP = string.IsNullOrEmpty(updateDto.CP) ? utilisateurExiste.CP : updateDto.CP;
                utilisateurExiste.ImageUrl = string.IsNullOrEmpty(updateDto.ImageUrl) ? utilisateurExiste.ImageUrl : updateDto.ImageUrl;
                utilisateurExiste.DateMaj = DateTime.UtcNow;


                // 🔹 Appel correct de UpdateUser
                var result = await this.UtilisateurRepository.UpdateUser(id, utilisateurExiste);

                return result;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<UtilisateurDto> GetByEmailAsync(string email)
        {
            return await this.UtilisateurRepository.GetByEmail(email);
        }

        public async Task<List<SortieDto>> GetSortiesUtilisateur(int utilisateurId)
        {
            return await this.UtilisateurRepository.GetSortiesByUtilisateurId(utilisateurId);
        }

        private string FormatName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return name;

            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name.ToLower());
        }

        public async Task<UtilisateurDto> ChangePassword(int id, string oldpassword, string newpassword)
        {
            return await this.UtilisateurRepository.ChangePassword(id, oldpassword, newpassword);
        }

        //public async Task<UtilisateurDto> BlockUser(int id)
        //{
        //  return await this.UtilisateurRepository.BlockUser(id);
        //}


        public async Task<bool> ArchiverUtilisateur(int id)
        {
            return await UtilisateurRepository.ArchiverUtilisateur(id);
        }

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

        public async Task<IEnumerable<UtilisateurDto>> GetUtilisateursParDate(DateTime dateDebut, DateTime dateFin)
        {
            return await UtilisateurRepository.GetUtilisateursParDate(dateDebut, dateFin);
        }

        public async Task<bool> RestaurerUtilisateurAsync(int id)
        {
            return await this.UtilisateurRepository.RestaurerUtilisateurAsync(id);
        }
        public async Task<IEnumerable<UtilisateurDto>> GetUsersByName(string nom)
        {
            return await UtilisateurRepository.GetUsersByName(nom);
        }

        public async Task<IEnumerable<UtilisateurDto>> GetTop10RecentUsers()
        {
            // Récupère tous les utilisateurs triés par date de création, du plus récent au plus ancien
            var utilisateurs = await this.UtilisateurRepository.GetAllAsync();

            // Trie par DateCreation en ordre décroissant et récupère les 10 premiers
            return utilisateurs.OrderByDescending(u => u.DateCreation).Take(10).ToList();
        }




    }
}
