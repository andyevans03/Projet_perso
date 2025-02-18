using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
// using Sortie.Infrastructure.Persistence.Entities;
using Sortie.Domain.Models;


namespace Sortie.Application
{
    public class CategorieService : ICategorieService
    {
        private readonly ICategorieRepository CategorieRepository;

        public CategorieService(ICategorieRepository CategorieRepository)
        {
            this.CategorieRepository = CategorieRepository;
        }

        public async Task<IEnumerable<CategorieDto>> GetAll()
        {

            return await this.CategorieRepository.GetAllAsync();
        }

        public async Task<CategorieDto?> GetById(int id)
        {
            return await this.CategorieRepository.GetByIdAsync(id);
        }

        public async Task<bool> DeleteCategorie(int id){
            return await this.CategorieRepository.DeleteCategorie(id);
        }
        public async Task<bool> CreateCategorie(String nouveauTitre){
            return await this.CategorieRepository.CreateCategorie(nouveauTitre);
        }
        public async Task<bool> ModifyCategorie(String titre, int id){
            return await this.CategorieRepository.ModifyCategorie(titre,id);
        }


        //public async Task<CategorieDto> AuthenticateCategorie(LoginEntity login)
        //{
        //    //return await this.CategorieRepository.AuthenticateCategorie(login);
        //}
    }
}
