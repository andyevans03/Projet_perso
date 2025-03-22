using Sortie.Application.Dtos;
using MediatR;

namespace Sortie.Application.Usecases
{
	public class CreationUtilisateurCommand : IRequest<bool>
	{
		public CreationUtilisateurDto UtilisateurDto { get; set; }  // Utilisation du DTO sp�cifique � la mise � jour
	}
}