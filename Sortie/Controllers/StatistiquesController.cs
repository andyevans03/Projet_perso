using Microsoft.AspNetCore.Mvc;
using System.Net;
using Sortie.Application;
using Sortie.Domain.Enums;
using Sortie.API.Models; 

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatistiquesController : ControllerBase
    {
        private readonly ISortieService _sortieService;
        private readonly IUtilisateurService _utilisateurService;
        private readonly IParticipationService _participationService;

        public StatistiquesController(ISortieService sortieService, IUtilisateurService utilisateurService, IParticipationService participationService)
        {
            _sortieService = sortieService;
            _utilisateurService = utilisateurService;
            _participationService = participationService;


        }

      
        [HttpGet]
        [ProducesResponseType(typeof(StatistiquesDto), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<StatistiquesDto>> GetStatistiques()
        {
            try
            {
                
                var sorties = await _sortieService.GetAll();
                var moderateurs = await _utilisateurService.GetModerators();
                var utilisateurs = await _utilisateurService.GetAll();
                var totalParticipants = await _sortieService.GetTotalParticipantsAcrossSorties();
                var utilisateursRecents = await _utilisateurService.GetTop10RecentUsers();

                var sortiesPayantes = sorties?.Count(s => s.Prix.HasValue && s.Prix > 0) ?? 0;
                var sortiesGratuites = sorties?.Count(s => !s.Prix.HasValue || s.Prix == 0) ?? 0;

                var result = new StatistiquesDto
                {
                    TotalSorties = sorties?.Count() ?? 0,
                    TotalModerateurs = moderateurs?.Count() ?? 0,
                    TotalUtilisateurs = utilisateurs?.Count() ?? 0,
                    totalParticipants = totalParticipants,
                    Utilisateurs = utilisateursRecents.ToList(),

                    TotalSortiesPayantes = sortiesPayantes,
                    TotalSortiesGratuites = sortiesGratuites,

                };

                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, "Une erreur est survenue.");
            }
        }
    }
}
