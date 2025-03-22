using Sortie.Application.Usecases;
using Sortie.Application.Contracts;
using Sortie.Application.Dtos;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;



namespace Sortie.Application.Usecases
{
    public class CreationUtilisateurCommandHandler : IRequestHandler<CreationUtilisateurCommand, bool>
    {
        private readonly IUtilisateurService UtilisateurService;
        private readonly ILogger<CreationUtilisateurCommandHandler> _logger;

        public CreationUtilisateurCommandHandler(IUtilisateurService utilisateurService, ILogger<CreationUtilisateurCommandHandler> logger)
        {
            UtilisateurService = utilisateurService;
            _logger = logger;
        }
        public async Task<bool> Handle(CreationUtilisateurCommand request, CancellationToken cancellationToken)
        {
            try
            {
                return await UtilisateurService.AddUser(request.UtilisateurDto);
            }
            catch (ArgumentException ex) // Laisser passer les erreurs de validation
            {
                _logger.LogWarning($"Validation échouée : {ex.Message}");
                throw;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError($"Erreur de mise à jour dans la base de données : {dbEx.Message}");
                throw new ApplicationException("Une erreur est survenue lors de la création de l'utilisateur.", dbEx);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur interne lors de la création de l'utilisateur : {ex.Message}");
                throw new ApplicationException("Une erreur interne est survenue.", ex);
            }
        }
    }
}
