using Sortie.Application.Dtos;
using MediatR;

namespace Sortie.Application.Usecases
{
	public class UpdateUtilisateurCommand : IRequest<bool>
	{
		public int Id { get; set; }
		public UpdateUtilisateurDto UtilisateurDto { get; set; }

		public UpdateUtilisateurCommand(int id, UpdateUtilisateurDto utilisateurDto)
		{
			Id = id;
			UtilisateurDto = utilisateurDto;
		} // Utilisation du DTO sp�cifique � la mise � jour
	}


}