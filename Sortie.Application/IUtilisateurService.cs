using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application
{
    public interface IUtilisateurService
    {
        Task<IEnumerable<UtilisateurDto>> GetAll();

        Task<UtilisateurDto> GetById(int id);


        Task<UtilisateurDto> GetByEmail(string email);

        Task<bool> UpdateAsync(UtilisateurDto utilisateur);

        Task<UtilisateurDto?> ChangerStatutAsync(int Id, StatutUtilisateurEnum nouveauStatut);

        //Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login);
    }
}
