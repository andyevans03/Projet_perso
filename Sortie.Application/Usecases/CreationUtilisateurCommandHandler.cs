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
                var result=  await UtilisateurService.AddUser(request.UtilisateurDto);
                return result; 
        }
    }
}
