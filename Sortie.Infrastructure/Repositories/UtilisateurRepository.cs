using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Sortie.Application.Usecases;
using System.Security.Cryptography;
using Google.Apis.Auth;



namespace Sortie.Infrastructure.Repositories
{
    public class UtilisateurRepository : RepositoryBase<UtilisateurDto>, IUtilisateurRepository
    {
        private readonly IMapper _mapper;
        private readonly ILogger<UtilisateurRepository> _logger;

        public UtilisateurRepository(M1i2425DbContext dbContext, IMapper mapper, ILogger<UtilisateurRepository> logger) : base(dbContext)
        {
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<UtilisateurDto>> GetAllAsync()
        {
            var UtilisateurList = await _dbContext.Utilisateurs
                .Include(u => u.Participations)
                .Include(u => u.Commentaires)
                .Include(u => u.NoterSorties)
                //.Include(u => u.SignalementSorties)
                //.Include(u => u.SignalementCommentaires)
                .Include(u => u.SortieFavorites)
                .ToListAsync();

            var UtilisateurEntityList = _mapper.Map<List<UtilisateurDto>>(UtilisateurList);

            return UtilisateurEntityList;
        }

        public async Task<UtilisateurDto> GetById(int id)
        {
            var Utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(x => x.Id == id);
            if (Utilisateur == null)
            {
                _logger.LogWarning($"Utilisateur ID {id} non trouvé.");
                throw new KeyNotFoundException($"Utilisateur ID {id} non trouvé.");
            }
            return _mapper.Map<UtilisateurDto>(Utilisateur);
        }

        public async Task<UtilisateurDto> GetByEmail(string email)
        {
            var Utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(x => x.Email == email);
            return _mapper.Map<UtilisateurDto>(Utilisateur);
        }


        public async Task<UtilisateurDto> CreateFromGoogleAsync(GoogleJsonWebSignature.Payload payload)
        {
            var utilisateur = new Sortie.Infrastructure.Persistence.Entities.Utilisateur
            {
                Email = payload.Email,
                Nom = payload.FamilyName,
                Prenom = payload.GivenName,
                ImageUrl = payload.Picture,
                DateCreation = DateTime.UtcNow
            };

            await _dbContext.Utilisateurs.AddAsync(utilisateur);
            await _dbContext.SaveChangesAsync();

            return new UtilisateurDto
            {
                Id = utilisateur.Id,
                Email = utilisateur.Email,
                Nom = utilisateur.Nom,
                Prenom = utilisateur.Prenom,
                ImageUrl = utilisateur.ImageUrl,
                DateCreation = utilisateur.DateCreation
            };
        }



        public async Task<UtilisateurDto> ChangeMail(int id, string email)
        {
            var Utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(x => x.Id == id);

            if (Utilisateur == null)
            {
                return null; // Utilisateur non trouvé
            }

            Utilisateur.Email = email; // Modifier l'email
            await _dbContext.SaveChangesAsync(); // Sauvegarder les modifications

            return _mapper.Map<UtilisateurDto>(Utilisateur);
        }

        public async Task<UtilisateurDto> ChangePassword(int id, string oldpassword, string newpassword)
        {
            var Utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(x => x.Id == id);

            if (Utilisateur == null)
            {
                return null; // Utilisateur non trouvé
            }

            var hashedOldPassword = HashPassword(oldpassword);

            if (Utilisateur.MotDePasse != hashedOldPassword)
            {
                return null; // Ancien mots de passe incorrect
            }

            Utilisateur.MotDePasse = HashPassword(newpassword);
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<UtilisateurDto>(Utilisateur);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _dbContext.Utilisateurs.AnyAsync(u => u.Email == email);
        }


        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password), "Le mot de passe ne peut pas être vide.");
            }

            // Hachage du mot de passe
            using (var sha256 = SHA256.Create())
            {
                // Convertir le mot de passe en tableau de bytes
                byte[] passwordBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convertir le tableau de bytes en chaîne Base64 pour le stocker
                return Convert.ToBase64String(passwordBytes);
            }
        }

        // Ajouter une nouvelle utilisateur
        public async Task<bool> AddUtilisateur(UtilisateurDto utilisateurDto)
        {
            if (string.IsNullOrEmpty(utilisateurDto.MotDePasse))
            {
                throw new ArgumentException("Le mot de passe est requis.");
            }

            var motDePasseHache = HashPassword(utilisateurDto.MotDePasse);

            try
            {
                _logger.LogInformation("Début de l'ajout de l'utilisateur.");
                var utilisateur = new Sortie.Infrastructure.Persistence.Entities.Utilisateur
                {
                    Id = utilisateurDto.Id,
                    Nom = utilisateurDto.Nom,
                    Prenom = utilisateurDto.Prenom,
                    Email = utilisateurDto.Email,
                    MotDePasse = motDePasseHache,
                    Longitude = utilisateurDto.Longitude,
                    Latitude = utilisateurDto.Latitude,
                    GooglePlaceId = utilisateurDto.GooglePlaceId,
                    DateDeNaissance = utilisateurDto.DateDeNaissance,
                    DateCreation = utilisateurDto.DateCreation,
                    ImageUrl = utilisateurDto.ImageUrl,
                    Genre = utilisateurDto.Genre,
                    Telephone = utilisateurDto.Telephone,
                    CP = utilisateurDto.CP,
                    AdressePostale = utilisateurDto.AdressePostale
                };

                // Ajouter l'utilisateur à la base de données
                await _dbContext.Utilisateurs.AddAsync(utilisateur);
                var result = await _dbContext.SaveChangesAsync();

                _logger.LogInformation($"Utilisateur ajouté avec succès : {utilisateur.Id}");

                // Retourner true si l'utilisateur a été ajouté avec succès (au moins une ligne affectée)
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de l'ajout de l'utilisateur : {ex}");
                // Gérer les erreurs d'ajout et retourner false
                return false;
            }
        }
        public async Task<bool> UpdateUser(int id, UtilisateurDto updateDto)
        {
            try
            {
                // Récupérer l'utilisateur depuis la base de données
                var utilisateur = await _dbContext.Utilisateurs.FindAsync(id);

                if (utilisateur == null)
                {
                    _logger.LogWarning($"Utilisateur avec ID {id} non trouvé.");
                    return false;
                }

                _logger.LogInformation($"Mise à jour de l'utilisateur {id}.");

                // Mise à jour uniquement des champs fournis et valides (vérification avant mise à jour)

                // Mise à jour de Nom si fourni
                if (!string.IsNullOrEmpty(updateDto.Nom))
                {
                    utilisateur.Nom = updateDto.Nom;
                }

                // Mise à jour de Prenom si fourni
                if (!string.IsNullOrEmpty(updateDto.Prenom))
                {
                    utilisateur.Prenom = updateDto.Prenom;
                }

                // Mise à jour de Genre si fourni
                if (!string.IsNullOrEmpty(updateDto.Genre))
                {
                    utilisateur.Genre = updateDto.Genre;
                }

                // Mise à jour de ImageUrl si fourni
                if (!string.IsNullOrEmpty(updateDto.ImageUrl))
                {
                    utilisateur.ImageUrl = updateDto.ImageUrl;
                }

                // Mise à jour de GooglePlaceId si fourni
                if (!string.IsNullOrEmpty(updateDto.GooglePlaceId))
                {
                    utilisateur.GooglePlaceId = updateDto.GooglePlaceId;
                }

                // Mise à jour de Latitude uniquement si fourni
                if (updateDto.Latitude.HasValue)
                {
                    utilisateur.Latitude = updateDto.Latitude.Value;
                }

                // Mise à jour du Téléphone si fourni
                if (!string.IsNullOrEmpty(updateDto.Telephone))
                {
                    utilisateur.Telephone = updateDto.Telephone;
                }


                // Mise à jour de l'adresse postale
                if (!string.IsNullOrEmpty(updateDto.AdressePostale))
                {
                    utilisateur.AdressePostale = updateDto.AdressePostale;
                }


                // Mise à jour du Code Postal
                if (!string.IsNullOrEmpty(updateDto.CP))
                {
                    utilisateur.CP = updateDto.CP;
                }

                // Mise à jour de Longitude uniquement si fourni
                if (updateDto.Longitude.HasValue)
                {
                    utilisateur.Longitude = updateDto.Longitude.Value;
                }

                // Mise à jour de DateDeNaissance uniquement si fourni et valide
                if (updateDto.DateDeNaissance != default(DateTime))
                {
                    utilisateur.DateDeNaissance = updateDto.DateDeNaissance;
                }

                // Mise à jour de DateMaj uniquement si fourni
                if (updateDto.DateMaj != default(DateTime))
                {
                    utilisateur.DateMaj = updateDto.DateMaj;
                }

                // Sauvegarde des modifications
                _dbContext.Utilisateurs.Update(utilisateur);

                var result = await _dbContext.SaveChangesAsync();

                if (result > 0)
                {
                    _logger.LogInformation($"Utilisateur {id} mis à jour avec succès.");
                    return true;
                }
                else
                {
                    _logger.LogWarning($"Aucune mise à jour effectuée pour l'utilisateur {id}.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la mise à jour de l'utilisateur : {ex}");
                return false;
            }
        }
        public async Task<bool> ArchiverUtilisateur(int id)
        {
            var utilisateur = await _dbContext.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
            {
                return false;
            }

            utilisateur.StatutUtilisateur = "Archivé";
            await _dbContext.SaveChangesAsync();

            return true;

        }


        public async Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login)
        {
            // Find user by email only first
            var utilisateur = await _dbContext.Utilisateurs
                .FirstOrDefaultAsync(u => u.Email == login.Email);

            if (utilisateur == null)
            {
                return null;
            }

            // Verify the hashed password
            if (!VerifyPassword(login.Password, utilisateur.MotDePasse))
            {
                return null;
            }

            return _mapper.Map<UtilisateurDto>(utilisateur);
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            try
            {
                // Hash the input password using the same method as registration
                var hashedInput = HashPassword(inputPassword);

                // Compare the hashes
                return hashedInput == storedHash;
            }
            catch
            {
                return false;
            }
        }

        //public async Task<UtilisateurDto> BlockUser(int id)
        //{
        // Récupérer l'utilisateur
        //  var utilisateur = await _dbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);

        // if (utilisateur == null)
        //{
        //  throw new Exception("Utilisateur non trouvé");
        //}

        // Bloquer l'utilisateur en définissant une date de verrouillage dans le futur
        //utilisateur.LockoutEnd = DateTimeOffset.MaxValue;//UtcNow.AddMinutes(); // Bloque pendant 30 minutes, par exemple

        // Sauvegarder les modifications dans la base de données
        //await _dbContext.SaveChangesAsync();
        //return _mapper.Map<UtilisateurDto>(utilisateur);
        //}


        public async Task<UtilisateurDto> GetUserById(int id)
        {
            var utilisateur = await _dbContext.Utilisateurs
                .Where(s => s.Id == id)
                .FirstOrDefaultAsync();

            if (utilisateur == null)
            {
                return null;
            }

            // Mapper l'entité Utilisateur en DTO et le retourner
            return new UtilisateurDto
            {
                Id = utilisateur.Id,
                Nom = utilisateur.Nom,
                Prenom = utilisateur.Prenom,
                Email = utilisateur.Email,
                MotDePasse = utilisateur.MotDePasse,
                Longitude = utilisateur.Longitude,
                Latitude = utilisateur.Latitude,
                GooglePlaceId = utilisateur.GooglePlaceId,
                DateDeNaissance = utilisateur.DateDeNaissance,
                DateMaj = utilisateur.DateMaj,
                DateCreation = utilisateur.DateCreation,
                ImageUrl = utilisateur.ImageUrl,
                Genre = utilisateur.Genre
            };
        }
        /// Recherche des modérateurs par nom ou prénom.
        public async Task<IList<UtilisateurDto>> GetModeratorsBySearch(string? search)
        {
            return await _dbContext.Utilisateurs
                .Where(u => u.StatutUtilisateur == "Modérateur"
                    && (string.IsNullOrEmpty(search) || u.Nom.Contains(search) || u.Prenom.Contains(search)))
                .Select(u => new UtilisateurDto
                {
                    Id = u.Id,
                    Nom = u.Nom,
                    Prenom = u.Prenom,
                    Email = u.Email,
                    ImageUrl = u.ImageUrl,
                    DateCreation = u.DateCreation
                })
                .ToListAsync();


        }

        public async Task<UtilisateurDto> BloquerUtilisateur(int id)
        {

            var user = await _dbContext.Utilisateurs
                .Where(u => u.StatutUtilisateur == "Utilisateur")
                .FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)

            {
                return null;
            }
            user.StatutUtilisateur = "Bloqué";
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<UtilisateurDto>(user);

        }

        public async Task<IEnumerable<UtilisateurDto>> GetModerators()
        {
            return await _dbContext.Utilisateurs
                .Where(u => u.StatutUtilisateur == "Modérateur") // Using "Modérateur" instead of "Moderator"
                .Select(u => new UtilisateurDto
                {
                    Id = u.Id,
                    Nom = u.Nom,
                    Prenom = u.Prenom,
                    Email = u.Email,
                    StatutUtilisateur = u.StatutUtilisateur
                })
                .ToListAsync();
        }


        public async Task<List<SortieDto>> GetSortiesByUtilisateurId(int utilisateurId)
        {
            var participations = await _dbContext.Participations
                .Where(p => p.IdUtilisateur == utilisateurId &&
                            p.StatutParticipation == "Validé" &&
                            p.IdSortieNavigation.StatutSortie == "Publié")
                .Include(p => p.IdSortieNavigation)
                .ToListAsync();

            if (participations == null || !participations.Any())
            {
                // Retourner une liste vide ou un message approprié
                return new List<SortieDto>();
            }

            var sorties = participations.Select(p => new SortieDto
            {
                Id = p.IdSortieNavigation.Id,
                Titre = p.IdSortieNavigation.Titre,
                Description = p.IdSortieNavigation.Description,
                DateSortie = p.IdSortieNavigation.DateSortie,
                Latitude = p.IdSortieNavigation.Latitude,
                Longitude = p.IdSortieNavigation.Longitude,
                GooglePlaceId = p.IdSortieNavigation.GooglePlaceId,
                Lieu = p.IdSortieNavigation.Lieu,
                NbrParticipant = p.IdSortieNavigation.NbrParticipant,
                MaxParticipant = p.IdSortieNavigation.MaxParticipant,
                DateMaj = p.IdSortieNavigation.DateMaj,
                DateCreation = p.IdSortieNavigation.DateCreation,
                ImageUrl = p.IdSortieNavigation.ImageUrl,
                Image1 = p.IdSortieNavigation.Image1,
                Image2 = p.IdSortieNavigation.Image2,
                Image3 = p.IdSortieNavigation.Image3,
                Image4 = p.IdSortieNavigation.Image4,
                Image5 = p.IdSortieNavigation.Image5,
                Actif = p.IdSortieNavigation.Actif,
                Prix = p.IdSortieNavigation.Prix,
                Statut = p.IdSortieNavigation.Statut,
                StatutSortie = p.IdSortieNavigation.StatutSortie
            }).ToList();

            return sorties;
        }


        public async Task<UtilisateurDto?> GetModeratorById(int id)
        {
            return await _dbContext.Utilisateurs
                .Where(u => u.Id == id && u.StatutUtilisateur == "Modérateur")
                .Select(u => new UtilisateurDto
                {
                    Id = u.Id,
                    Nom = u.Nom,
                    Prenom = u.Prenom,
                    Email = u.Email,
                    StatutUtilisateur = u.StatutUtilisateur
                })
                .FirstOrDefaultAsync();
        }


        public async Task<bool> UpdateAsync(UtilisateurDto utilisateur)
        {
            var existingUser = await _dbContext.Utilisateurs.FindAsync(utilisateur.Id);

            if (existingUser == null)
            {
                return false;
            }

            // Update fields
            existingUser.Nom = utilisateur.Nom;
            existingUser.Prenom = utilisateur.Prenom;
            existingUser.Email = utilisateur.Email;
            existingUser.StatutUtilisateur = "Modérateur"; // Ensure it's a moderator

            _dbContext.Utilisateurs.Update(existingUser);
            await _dbContext.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var existingUser = await _dbContext.Utilisateurs.FindAsync(id);

            if (existingUser == null)
            {
                return false;
            }

            _dbContext.Utilisateurs.Remove(existingUser);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        // Permet de filitrer les modérateurs par date d'embauche 
        public async Task<IList<UtilisateurDto>> FilterModeratorsByDate(DateTime dateEmbaucheMin, DateTime dateEmbaucheMax)
        {
            return await _dbContext.Utilisateurs
                .Where(u => u.StatutUtilisateur == "Modérateur"
                    && u.DateEmbauche >= dateEmbaucheMin
                    && u.DateEmbauche <= dateEmbaucheMax)
                .Select(u => new UtilisateurDto
                {
                    Id = u.Id,
                    Nom = u.Nom,
                    Prenom = u.Prenom,
                    Email = u.Email,
                    ImageUrl = u.ImageUrl,
                    DateCreation = u.DateCreation,
                    DateEmbauche = u.DateEmbauche
                })
                .ToListAsync();
        }

        public async Task<Utilisateur> GetByIdAsync(int id)
        {
            return await _dbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }


        public async Task<bool> RestaurerUtilisateurAsync(int id)
        {
            var utilisateur = await _dbContext.Utilisateurs.FindAsync(id);

            if (utilisateur == null ||
                (utilisateur.StatutUtilisateur != "Archivé" &&
                 utilisateur.StatutUtilisateur != "Bloqué"))
            {
                return false; // Retourne false si l'utilisateur n'existe pas ou ne peut pas être restauré
            }

            utilisateur.StatutUtilisateur = "Utilisateur";
            await _dbContext.SaveChangesAsync();
            return true; // Succès

        }
        public async Task<UtilisateurDto> DebloquerUtilisateur(int id)
        {
            var user = await _dbContext.Utilisateurs
                .Where(x => x.StatutUtilisateur == "Bloqué")
                .FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
            {
                return null;
            }
            user.StatutUtilisateur = "Utilisateur";
            await _dbContext.SaveChangesAsync();
            return _mapper.Map<UtilisateurDto>(user);
        }

        public async Task<IEnumerable<UtilisateurDto>> GetUtilisateursParDate(DateTime dateDebut, DateTime dateFin)
        {
            var utilisateurs = await _dbContext.Utilisateurs
                .Where(u => u.DateCreation >= dateDebut && u.DateCreation <= dateFin)
                .ToListAsync();

            return _mapper.Map<List<UtilisateurDto>>(utilisateurs);
        }

        public async Task<IEnumerable<UtilisateurDto>> GetUsersByName(string nom)
        {
            var utilisateurs = await _dbContext.Utilisateurs
                .Where(u => u.Nom.Contains(nom) && u.StatutUtilisateur == "Utilisateur")
                .ToListAsync();

            return _mapper.Map<List<UtilisateurDto>>(utilisateurs);
        }

    }
}



