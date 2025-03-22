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
    public class CreationSortieCommandHandler : IRequestHandler<CreationSortieCommand, bool>
    {
        private readonly ISortieService SortieService;
        private readonly ILogger<CreationSortieCommandHandler> _logger;

        public CreationSortieCommandHandler(ISortieService sortieService, ILogger<CreationSortieCommandHandler> logger)
        {
            SortieService = sortieService;
            _logger = logger;
        }
        public async Task<bool> Handle(CreationSortieCommand request, CancellationToken cancellationToken)
        {
            var result = await SortieService.AddSortie(request.SortieDto);

            return result;

        }
    }
}
