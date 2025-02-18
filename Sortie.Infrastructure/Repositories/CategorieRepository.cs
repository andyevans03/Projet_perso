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

        public async Task<CategorieDto> CreateAsync(CategorieDto categorieDto)
        {
            if (categorieDto == null)
            {
                throw new ArgumentNullException(nameof(categorieDto), "CategorieDto ne peut pas �tre null.");
            }

            // Mapper le DTO en entit� `Categorie`
            var categorieEntity = _mapper.Map<Categorie>(categorieDto);

            // Ajouter l'entit� � la base de donn�es
            _dbContext.Categories.Add(categorieEntity);
            await _dbContext.SaveChangesAsync();

            // Mapper l'entit� cr��e en DTO pour la r�ponse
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

            // Mapper les nouvelles valeurs dans l'entit� existante
            _mapper.Map(categorieDto, existingCategorie);

            // Sauvegarde des changements
            await _dbContext.SaveChangesAsync();

            // Retourner la cat�gorie mise � jour sous forme de DTO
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

    }
}
