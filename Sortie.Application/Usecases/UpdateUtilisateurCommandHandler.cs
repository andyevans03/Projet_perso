using Sortie.Application.Usecases;
using Sortie.Application.Contracts;
using Sortie.Application.Dtos;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;



//namespace Sortie.Application.Usecases
//{
  //  public class UpdateUtilisateurCommandHandler : IRequestHandler<UpdateUtilisateurCommand, bool>
    //{
      //  private readonly IUtilisateurService UtilisateurService;
        //private readonly ILogger<UpdateUtilisateurCommandHandler> _logger;

        //public UpdateUtilisateurCommandHandler(IUtilisateurService utilisateurService, ILogger<UpdateUtilisateurCommandHandler> logger)
        //{
          //  UtilisateurService = utilisateurService;
            //_logger = logger;
        //}
        //public async Task<bool> Handle(UpdateUtilisateurCommand request, CancellationToken cancellationToken)
        //{
          //  try
            //{
              //  return await UtilisateurService.UpdateUser(request.UtilisateurDto);
            //}
            //catch (KeyNotFoundException ex)
            //{
              //  _logger.LogWarning($"Utilisateur non trouvé : {ex.Message}");
               // throw new KeyNotFoundException("Utilisateur non trouvé.", ex);
            //}
            //catch (DbUpdateException dbEx)
            //{
              //  _logger.LogError($"Erreur de mise à jour dans la base de données : {dbEx.Message}");
                //throw new ApplicationException("Une erreur est survenue lors de la mise à jour de l'utilisateur.", dbEx);
            //}
            //catch (Exception ex)
            //{
              //  _logger.LogError($"Erreur lors de la mise à jour de l'utilisateur : {ex.Message}");
               // throw new ApplicationException("Une erreur interne est survenue lors de la mise à jour de l'utilisateur.", ex);
           // }
        //}
   // }
//}
