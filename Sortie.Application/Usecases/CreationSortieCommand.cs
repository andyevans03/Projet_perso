using Sortie.Application.Dtos;
using MediatR;

namespace Sortie.Application.Usecases
{
	public class CreationSortieCommand: IRequest<bool>
	{
		public UpdateSortieDto SortieDto { get; set; }  // Utilisation du DTO sp�cifique � la mise � jour
	}
}