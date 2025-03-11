using Sortie.Application.Usecases;
using Sortie.Application.Contracts;
using Sortie.Application.Dtos;
using MediatR;
using System.Threading;
using System.Threading.Tasks;




namespace Sortie.Application.Usecases
{
    public class UpdateUtilisateurCommandHandler : IRequestHandler<UpdateUtilisateurCommand, bool>
    {
        private readonly IUtilisateurService UtilisateurService;

        public UpdateUtilisateurCommandHandler(IUtilisateurService utilisateurService)
        {
            UtilisateurService = utilisateurService;
        }

        public async Task<bool> Handle(UpdateUtilisateurCommand request, CancellationToken cancellationToken)
        {
            return await UtilisateurService.UpdateUser(request.UtilisateurDto);
        }
    }
}
