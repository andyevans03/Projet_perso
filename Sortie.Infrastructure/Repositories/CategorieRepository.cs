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

<<<<<<< HEAD
        public async Task<CategorieDto> CreateAsync(CategorieDto categorieDto)
        {
            if (categorieDto == null)
            {
                throw new ArgumentNullException(nameof(categorieDto), "CategorieDto ne peut pas être null.");
            }

            // Mapper le DTO en entité `Categorie`
            var categorieEntity = _mapper.Map<Categorie>(categorieDto);

            // Ajouter l'entité à la base de données
            _dbContext.Categories.Add(categorieEntity);
            await _dbContext.SaveChangesAsync();

            // Mapper l'entité créée en DTO pour la réponse
            var createdCategorieDto = _mapper.Map<CategorieDto>(categorieEntity);
            return createdCategorieDto;
        }


        public async Task<CategorieDto?> UpdateAsync(int id, CategorieDto categorieDto)
        {
            var existingCategorie = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCategorie == null)
            {
                return null; // Retourne 404 Not Found
            }

            // Mapper les nouvelles valeurs dans l'entité existante
            _mapper.Map(categorieDto, existingCategorie);

            // Sauvegarde des changements
            await _dbContext.SaveChangesAsync();

            // Retourner la catégorie mise à jour sous forme de DTO
            return _mapper.Map<CategorieDto>(existingCategorie);
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var existingCategorie = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existingCategorie == null)
            {
                return false; // Retourne 404 Not Found
            }

            _dbContext.Categories.Remove(existingCategorie);
            await _dbContext.SaveChangesAsync();
            return true;
        }
=======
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

        
>>>>>>> 8f718f00b361998713dae9bf74b601c48896da88

    }
}
