using Sortie.Application.Dtos;
using MediatR;

namespace Sortie.Application.Usecases
{
	public class UpdateSortieCommand : IRequest<bool>
	{
		public int Id { get; set; }
		public UpdateSortieDto SortieDto { get; set; }  // Utilisation du DTO spécifique à la mise à jour
	}
}