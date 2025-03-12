using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sortie.Domain.Enums;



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

        public async Task<SortieDto> AddSortie(SortieDto sortieDto)
        {
            // Vérifier que l'utilisateur existe dans la base de données
            var utilisateur = await this.UtilisateurRepository.GetById(sortieDto.IdUtilisateurDto);

            if (utilisateur == null)
            {
                throw new InvalidOperationException("Utilisateur non trouvé");
            }

            if (sortieDto.Prix == null)
            {
                throw new ArgumentException("Le champ Prix doit être rempli.");
            }

            if (string.IsNullOrEmpty(sortieDto.Titre) || string.IsNullOrEmpty(sortieDto.Description) ||
                string.IsNullOrEmpty(sortieDto.Lieu) ||
                 string.IsNullOrEmpty(sortieDto.ImageUrl))
            {
                throw new ArgumentException("Tous les champs doivent être rempli.");
            }

            if (sortieDto.DateSortie == default(DateTime))
            {
                throw new ArgumentException("Le champ DateSortie doit être rempli.");
            }

            if (sortieDto.MaxParticipant <= 0)
            {
                throw new ArgumentException("Le champ MaxParticipant doit être rempli avec un nombre minimum 1.");
            }

            // Associer l'utilisateur à la sortie DTO avant d'envoyer au repository
            sortieDto.IdUtilisateurDto = utilisateur.Id;

            // Appel au repository pour ajouter la sortie
            var createdSortie = await this.SortieRepository.AddSortie(sortieDto);

            return createdSortie;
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





    }
}
