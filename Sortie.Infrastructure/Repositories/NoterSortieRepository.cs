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
    public class NoterSortieRepository : RepositoryBase<NoterSortieDto>, INoterSortieRepository
    {
        private readonly IMapper _mapper;

        public NoterSortieRepository(M1i2425DbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _mapper = mapper;
        }

        public async Task<NoterSortieDto> CreateNoteSortie(NoterSortieDto note)
        {

            var noteEntity = _mapper.Map<NoterSortie>(note);

            _dbContext.NoterSorties.Add(noteEntity);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<NoterSortieDto>(noteEntity);
        }

        public async Task<bool> DeleteNoteSortie(int idSortie, int idUtilisateur)
        {
            var note = await _dbContext.NoterSorties
                .FirstOrDefaultAsync(n => n.IdSortie == idSortie && n.IdUtilisateur == idUtilisateur);

            if (note == null)
            {
                return false;
            }

            _dbContext.NoterSorties.Remove(note);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<NoterSortieDto>> GetAllAsync()
        {
            var NoterSortieList = await _dbContext.NoterSorties.ToListAsync();

            var NoterSortieEntityList = _mapper.Map<List<NoterSortieDto>>(NoterSortieList);

            return NoterSortieEntityList;
        }

        public async Task<IEnumerable<UtilisateurDto>> GetNoteursDeSortie(int idSortie)
        {
            var utilisateurs = await _dbContext.NoterSorties
                .Where(n => n.IdSortie == idSortie)
                .Select(n => n.IdUtilisateurNavigation) // Récupérer les utilisateurs
                .ToListAsync();

            return _mapper.Map<List<UtilisateurDto>>(utilisateurs);
        }

        public async Task<IEnumerable<SortieDto>> GetSortiesNoterParUtilisateur(int idUtilisateur)
        {
            var sorties = await _dbContext.NoterSorties
                .Where(n => n.IdUtilisateur == idUtilisateur)
                .Select(n => n.IdSortieNavigation)
                .ToListAsync();

            return _mapper.Map<List<SortieDto>>(sorties);
        }


        public async Task<NoterSortieDto> ModifyNoteSortie(NoterSortieDto note)
        {
            var existingNote = await _dbContext.NoterSorties
                .FirstOrDefaultAsync(n => n.IdSortie == note.IdSortie && n.IdUtilisateur == note.IdUtilisateur);

            if (existingNote == null)
            {
                throw new KeyNotFoundException("Note de sortie introuvable.");
            }

            existingNote.Note = note.Note;
            existingNote.DateNotation = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return _mapper.Map<NoterSortieDto>(existingNote);
        }

    }
}
