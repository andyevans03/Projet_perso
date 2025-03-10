using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface INoterSortieService
    {
        Task<IEnumerable<NoterSortieDto>> GetAll();
        Task<IEnumerable<SortieDto>> GetSortiesNoterParUtilisateur(int idUtilisateur);
        Task<IEnumerable<UtilisateurDto>> GetNoteursDeSortie(int idSortie);
        Task<NoterSortieDto> CreateNoteSortie(NoterSortieDto note);
        Task<NoterSortieDto> ModifyNoteSortie(NoterSortieDto note);
        Task<bool> DeleteNoteSortie(int idSortie, int idUtilisateur);

    }
}
