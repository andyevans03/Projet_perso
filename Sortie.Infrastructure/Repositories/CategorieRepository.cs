using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Infrastructure.Repositories
{
    public class CategorieRepository : RepositoryBase<CategorieDto>, ICategorieRepository
    {
        private readonly IMapper _mapper;

        public CategorieRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategorieDto>> GetAllAsync()
        {
            var CategorieList = await _dbContext.Categories.ToListAsync();

            var CategorieEntityList = _mapper.Map<List<CategorieDto>>(CategorieList);

            return CategorieEntityList;
        }


        public async Task<CategorieDto?> GetByIdAsync(int id)
        {
            var categorie = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            return categorie != null ? _mapper.Map<CategorieDto>(categorie) : null;
        }

        public async Task<bool> DeleteCategorie(int id){
            var categorie = await _dbContext.Categories.FindAsync(id);
            if (categorie == null){
                return false;
            }

            _dbContext.Categories.Remove(categorie);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> CreateCategorie(String nouveauTitre){
            if (string.IsNullOrWhiteSpace(nouveauTitre)){
                return false;
            }

            var categorie = new Categorie { Titre = nouveauTitre };
            _dbContext.Categories.Add(categorie);
            await _dbContext.SaveChangesAsync();
            return true;

        }
        public async Task<bool> ModifyCategorie(String titre,int id){
            var categorie = await _dbContext.Categories.FindAsync(id);
            if (categorie == null){
                return false;
            }
            if (string.IsNullOrWhiteSpace(titre)){
                return false;
            }
            categorie.Titre = titre;
            await _dbContext.SaveChangesAsync();
            return true;
        }

        

    }
}
