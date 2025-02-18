using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
// using Sortie.Infrastructure.Persistence.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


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

        public async Task<CategorieDto> CreateAsync(CategorieDto categorieDto)
        {
            return await CategorieRepository.CreateAsync(categorieDto);
        }

        public async Task<CategorieDto?> Update(int id, CategorieDto categorieDto)
        {
            return await CategorieRepository.UpdateAsync(id, categorieDto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await CategorieRepository.DeleteAsync(id);
        }

        //public async Task<CategorieDto> AuthenticateCategorie(LoginEntity login)
        //{
        //    //return await this.CategorieRepository.AuthenticateCategorie(login);
        //}
    }
}
