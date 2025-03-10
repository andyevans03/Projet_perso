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
    public class NoterSortieService : INoterSortieService
    {
        private readonly INoterSortieRepository NoterSortieRepository;

        public NoterSortieService(INoterSortieRepository NoterSortieRepository)
        {
            this.NoterSortieRepository = NoterSortieRepository;
        }

        public Task<NoterSortieDto> CreateNoteSortie(NoterSortieDto note)
        {
            return this.NoterSortieRepository.CreateNoteSortie(note);
        }

        public Task<bool> DeleteNoteSortie(int idSortie, int idUtilisateur)
        {
            return this.NoterSortieRepository.DeleteNoteSortie(idSortie, idUtilisateur);

        }

        public async Task<IEnumerable<NoterSortieDto>> GetAll()
        {

            return await this.NoterSortieRepository.GetAllAsync();
        }

        public Task<IEnumerable<UtilisateurDto>> GetNoteursDeSortie(int idSortie)
        {
            return this.NoterSortieRepository.GetNoteursDeSortie(idSortie);
        }

        public Task<IEnumerable<SortieDto>> GetSortiesNoterParUtilisateur(int idUtilisateur)
        {
            return this.NoterSortieRepository.GetSortiesNoterParUtilisateur(idUtilisateur);
        }

        public Task<NoterSortieDto> ModifyNoteSortie(NoterSortieDto note)
        {
            return this.NoterSortieRepository.ModifyNoteSortie(note);
        }
    }
}
