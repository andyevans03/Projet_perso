using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Domain.Enums;
using Google.Apis.Auth;

namespace Sortie.Application.Contracts
{
    public interface IUtilisateurRepository : IAsyncRepository<UtilisateurDto>
    {
        Task<IEnumerable<UtilisateurDto>> GetAllAsync();
        
        Task<List<SortieDto>> GetSortiesByUtilisateurId(int utilisateurId);
        Task<UtilisateurDto> GetById(int id);

        Task<bool> EmailExistsAsync(string email);

        Task<UtilisateurDto> CreateFromGoogleAsync(GoogleJsonWebSignature.Payload payload);

        Task<UtilisateurDto> GetByEmail(string email);
        Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login);

        Task<UtilisateurDto> ChangeMail(int id,string email);

        Task<bool> UpdateUser(int id, UtilisateurDto updateDto);

        Task<bool> AddUtilisateur(UtilisateurDto utilisateurDto);

        //Task<UtilisateurDto> BlockUser(int id);

        Task<UtilisateurDto> ChangePassword(int id,string oldpassword, string newpassword);

        Task<bool> ArchiverUtilisateur(int id);

        //Task<UtilisateurDto> AuthenticateUtilisateur(LoginEntity login);

        Task<IList<UtilisateurDto>> GetModeratorsBySearch(string? search);

        Task<UtilisateurDto> BloquerUtilisateur(int id);
        Task<UtilisateurDto> DebloquerUtilisateur(int id);

        Task<IEnumerable<UtilisateurDto>> GetModerators();

        Task<UtilisateurDto?> GetModeratorById(int id);


        Task<bool> UpdateAsync(UtilisateurDto utilisateur);

        Task<bool> DeleteAsync(int id);

        Task<IList<UtilisateurDto>> FilterModeratorsByDate(DateTime dateEmbaucheMin, DateTime dateEmbaucheMax);
        Task<bool> RestaurerUtilisateurAsync(int id);
        Task<IEnumerable<UtilisateurDto>> GetUtilisateursParDate(DateTime dateDebut, DateTime dateFin);
            Task<IEnumerable<UtilisateurDto>> GetUsersByName(string nom);

    }
}