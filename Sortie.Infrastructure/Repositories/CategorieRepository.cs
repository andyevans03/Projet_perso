using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Sortie.Application.Contracts;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System.Drawing;
using System.Drawing.Imaging;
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
            if (!string.IsNullOrEmpty(categorieDto.Image))
            {
                categorieDto.Image = OptimizeImageBase64(categorieDto.Image);
            }

            var entity = _mapper.Map<Categorie>(categorieDto);
            _dbContext.Categories.Add(entity);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<CategorieDto>(entity);
        }

        // Ajoutez cette méthode privée dans la même classe
        private string OptimizeImageBase64(string base64String)
        {
            try
            {
                // 1. Décodage base64
                byte[] imageBytes = Convert.FromBase64String(base64String);

                // 2. Validation basique (taille max 1MB)
                if (imageBytes.Length <= 1024 * 1024) // 1MB
                    return base64String;

                // 3. Réduction naïve (dans la pratique, préférez le recadrage côté client)
                byte[] reducedBytes = new byte[imageBytes.Length / 2];
                Buffer.BlockCopy(imageBytes, 0, reducedBytes, 0, reducedBytes.Length);

                return Convert.ToBase64String(reducedBytes);
            }
            catch
            {
                return base64String; // Fallback sécurisé
            }
        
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
