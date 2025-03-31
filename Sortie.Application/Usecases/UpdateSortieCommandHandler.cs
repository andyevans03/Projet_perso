using Sortie.Application.Usecases;
using Sortie.Application.Contracts;
using MediatR;
using System.Threading;
using System.Threading.Tasks;




namespace Sortie.Application.Usecases
{
    public class UpdateSortieCommandHandler : IRequestHandler<UpdateSortieCommand, bool>
    {
        private readonly ISortieRepository SortieRepository;

        public UpdateSortieCommandHandler(ISortieRepository sortieRepository)
        {
            SortieRepository = sortieRepository;
        }

        public async Task<bool> Handle(UpdateSortieCommand request, CancellationToken cancellationToken)
        {
            var sortie = await SortieRepository.GetById(request.Id);
            if (sortie == null)
                return false;
            
            request.SortieDto.DateMaj=DateTime.UtcNow;
            request.SortieDto.StatutSortie= "En Attente";
            // Mettre � jour les propri�t�s de l'entit� avec les valeurs du DTO
            if (request.SortieDto.Titre != null) sortie.Titre = request.SortieDto.Titre;
            if (request.SortieDto.Description != null) sortie.Description = request.SortieDto.Description;
            if (request.SortieDto.DateSortie != default) sortie.DateSortie = request.SortieDto.DateSortie;
            if (request.SortieDto.Latitude != default) sortie.Latitude = request.SortieDto.Latitude;
            if (request.SortieDto.Longitude != default) sortie.Longitude = request.SortieDto.Longitude;
            if (request.SortieDto.Lieu != null) sortie.Lieu = request.SortieDto.Lieu;
            if (request.SortieDto.MaxParticipant != default) sortie.MaxParticipant = request.SortieDto.MaxParticipant;
            if (request.SortieDto.DateMaj != default) sortie.DateMaj = request.SortieDto.DateMaj;
            if (request.SortieDto.StatutSortie != default) sortie.StatutSortie = request.SortieDto.StatutSortie;
            if (request.SortieDto.Actif !=default) sortie.Actif = request.SortieDto.Actif;
            if (request.SortieDto.Prix.HasValue) sortie.Prix = request.SortieDto.Prix.Value;
            if (request.SortieDto.CategoryIds != null) sortie.CategoryIds = request.SortieDto.CategoryIds;
            if (request.SortieDto.ImageUrl != null) sortie.ImageUrl = request.SortieDto.ImageUrl;
            
            // Sauvegarder les modifications
            await SortieRepository.UpdateAsync(sortie);
            return true;
        }
    }
}
