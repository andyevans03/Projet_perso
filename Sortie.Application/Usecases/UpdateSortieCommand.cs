using Sortie.Application.Dtos;
using MediatR;

namespace Sortie.Application.Usecases
{
	public class UpdateSortieCommand : IRequest<bool>
	{
		public int Id { get; set; }
		public UpdateSortieDto SortieDto { get; set; }  // Utilisation du DTO sp�cifique � la mise � jour

		public UpdateSortieCommand(int id, UpdateSortieDto sortieDto)
		{
			Id = id;
			SortieDto = sortieDto;
		} // Utilisation du DTO sp�cifique � la mise � jour
	}
}