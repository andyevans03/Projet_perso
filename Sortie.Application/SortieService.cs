using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Enums;
using Sortie.Application.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Sortie.Application
{
    public class SortieService : ISortieService
    {
        private readonly ISortieRepository SortieRepository;
        private readonly IUtilisateurRepository UtilisateurRepository;
       

        public SortieService(ISortieRepository SortieRepository, IUtilisateurRepository UtilisateurRepository)
        {
            this.SortieRepository = SortieRepository;
            this.UtilisateurRepository = UtilisateurRepository;
        }

        public async Task<IEnumerable<SortieDto>> GetAll()
        {

            return await this.SortieRepository.GetAllAsync();
        }

        public async Task<SortieDto> GetById(int id)
        {
            return await this.SortieRepository.GetById(id);
        }

        public async Task<IList<SortieDto>> GetSortiesByFiltres(FiltreSortie filtres)
        {
            return await this.SortieRepository.GetSortiesByFiltres(filtres);
        }
        public async Task<IEnumerable<UtilisateurDto>> GetParticipants(int sortieId)
        {
            return await this.SortieRepository.GetParticipantsBySortieId(sortieId);
        }

        public async Task<IEnumerable<ParticipationDto>> GetReservations(int id)
        {

            return await this.SortieRepository.GetReservations(id);
        }

        public async Task<bool> DeleteReservation(int idUtilisateur, int idSortie)
        {
            return await SortieRepository.DeleteReservation(idUtilisateur, idSortie);
        }

        public async Task<IEnumerable<SortieDto>> GetRecentSorties(int lastDays)
        {
            return await this.SortieRepository.GetRecentSorties(lastDays);
        }

        public async Task<bool> AddSortie(CreationSortieDto sortiedto)
        {
            try
            {
                // Vérifier que l'utilisateur existe dans la base de données
                var utilisateur = await this.UtilisateurRepository.GetById(sortiedto.IdUtilisateurDto);
                if (utilisateur == null)
                {
                    throw new InvalidOperationException("Utilisateur non trouvé");
                }

                // Validation des champs
                if (sortiedto.Prix == null)
                {
                    throw new ArgumentException("Le champ Prix doit être rempli.");
                }

                if (string.IsNullOrEmpty(sortiedto.Titre) || string.IsNullOrEmpty(sortiedto.Description) ||
                    string.IsNullOrEmpty(sortiedto.Lieu) || string.IsNullOrEmpty(sortiedto.ImageUrl))
                {
                    throw new ArgumentException("Tous les champs doivent être remplis.");
                }

                if (sortiedto.DateSortie == default(DateTime))
                {
                    throw new ArgumentException("Le champ DateSortie doit être rempli.");
                }

                if (sortiedto.MaxParticipant <= 0)
                {
                    throw new ArgumentException("Le champ MaxParticipant doit être rempli avec un nombre minimum 1.");
                }

                sortiedto.DateCreation = DateTime.Now;
                sortiedto.StatutSortie = "Publié";
                sortiedto.IdUtilisateurDto = utilisateur.Id;
                // Création de la sortie
                var sortieDto = new SortieDto
                {
                    Titre = sortiedto.Titre,
                    Description = sortiedto.Description,
                    DateSortie = sortiedto.DateSortie,
                    Latitude = sortiedto.Latitude,
                    Longitude = sortiedto.Longitude,
                    GooglePlaceId = sortiedto.GooglePlaceId,
                    Lieu = sortiedto.Lieu,
                    MaxParticipant = sortiedto.MaxParticipant,
                    DateCreation = sortiedto.DateCreation,
                    ImageUrl = sortiedto.ImageUrl,
                    Image1 = sortiedto.Image1,
                    Image2 = sortiedto.Image2,
                    Image3 = sortiedto.Image3,
                    Image4 = sortiedto.Image4,
                    Image5 = sortiedto.Image5,
                    Actif = sortiedto.Actif,
                    Prix = sortiedto.Prix,
                    StatutSortie = sortiedto.StatutSortie,
                    IdUtilisateurDto = sortiedto.IdUtilisateurDto,
                    CategoryIds = sortiedto.CategoryIds,
                };

                // Ajouter la sortie à la base de données
                var createdSortie = await this.SortieRepository.AddSortie(sortieDto);

                return createdSortie;
            }
            catch (ArgumentException ex)
            {
                // Log exception et retourner un message d'erreur
                throw new ApplicationException(ex.Message);
            }
            catch (Exception)
            {

                throw new ApplicationException("Une erreur interne est survenue lors de l'ajout de la sortie.");
            }
        }

        public async Task<SortieDto> GetSortieById(int id)
        {
            return await SortieRepository.GetSortieById(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await SortieRepository.DeleteAsync(id);
        }



        public async Task<bool> PublierSorties(int id)
        {
            return await SortieRepository.PublierSorties(id);
        }

        public async Task<bool> EnregistrerBrouillonAsync(int id)
        {
            return await SortieRepository.EnregistrerBrouillonAsync(id);  // Appel de la méthode du repository
        }

        public async Task<bool> SupprimerBrouillonsAsync(int id)
        {
            return await SortieRepository.SupprimerBrouillonsAsync(id);  // Appel du repository pour changer le statut
        }

        public async Task<SortieDto?> ChangerStatutAsync(int Id, StatutSortieEnum nouveauStatut)
        {
            return await SortieRepository.ChangerStatutAsync(Id, nouveauStatut);
        }

        public async Task<IEnumerable<SortieDto>> SearchSortiesByTitle(string title)
        {
            return await this.SortieRepository.SearchSortiesByTitle(title);
        }

        public async Task<IEnumerable<SortieDto>> SearchSortiesByDescription(string description)
        {
            return await this.SortieRepository.SearchSortiesByDescription(description);
        }

        public async Task<IEnumerable<SortieDto>> GetSortiesCreerParUtilisateur(int idUtilisateur)
        {
            return await this.SortieRepository.GetSortiesCreerParUtilisateur(idUtilisateur);
        }


        public async Task<IEnumerable<SortieDto>> GetPopularSortiesAsync(int top)
        {
            return await SortieRepository.GetPopularSortiesAsync(top);
        }

        public async Task<IEnumerable<CategorieStatDto>> GetNombreSortiesParCategorie()
        {
            return await SortieRepository.GetNombreSortiesParCategorie();
        }

<<<<<<< HEAD
        public async Task<bool> EstReserveeParUtilisateur(int sortieId, int utilisateurId)
        {
            return await SortieRepository.EstReserveeParUtilisateur(sortieId, utilisateurId);
        }
=======
        public async Task<int> GetTotalParticipantsAcrossSorties()
        {
            return await SortieRepository.GetTotalParticipantsAcrossSorties();
        }

>>>>>>> 124-statistiques



    }
}
