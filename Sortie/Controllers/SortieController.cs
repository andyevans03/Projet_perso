using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System.Net;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SortieController : ControllerBase
    {
        private readonly ISortieService SortieService;
        private readonly IParticipationService ParticipationService;
        private readonly IConfiguration Configuration;

        public SortieController(ISortieService sortieService, IParticipationService ParticipationService, IConfiguration configuration)
        {
            this.SortieService = sortieService;
            this.ParticipationService = ParticipationService;
            this.Configuration = configuration;
        }

        // GET: api/<SortieController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SortieDto>>> GetAll()
        {
            var list = await this.SortieService.GetAll();
            return Ok(list);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SortieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<SortieDto>> GetById(int id)
        {
            var sortie = await this.SortieService.GetById(id);
            if (sortie == null)
            {
                return NotFound();
            }
            return Ok(sortie);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SortieDto>>> GetSortiesByFiltres([FromQuery]FiltreSortie filtres)
        {
            var list = await this.SortieService.GetSortiesByFiltres(filtres);
            return Ok(list);
        }


        // Retourner toutes les réservations sur une sortie
        // GET: api/<SortieController>/{id}/reservation
        [HttpGet("{id}/reservation")]
        [ProducesResponseType(typeof(IEnumerable<ParticipationDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<IList<ParticipationDto>>> GetReservations(int id)
        {
            var list = await this.SortieService.GetReservations(id);

            if (list == null || !list.Any())
            {
                return NotFound();
            }

            return Ok(list);
        }

       [HttpPost("{idSortie}/reserver/{idUtilisateur}")]
       [ProducesResponseType(typeof(ParticipationDto), (int)HttpStatusCode.Created)]
       [ProducesResponseType((int)HttpStatusCode.BadRequest)]
       public async Task<ActionResult<ParticipationDto>> ReserverSortie(int idSortie, int idUtilisateur)
       {
           var participation = await ParticipationService.ReserverSortie(idSortie, idUtilisateur);

           if (participation == null)
           {
               return BadRequest("Impossible d'effectuer la réservation.");
           }

           return CreatedAtAction(nameof(ReserverSortie), new { id = participation.IdSortie }, participation);
       }


        [HttpDelete("api/sorties/{idSortie}/reserver/{idUtilisateur}")]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult> DeleteReservation(int idSortie, int idUtilisateur)
        {
            var result = await this.SortieService.DeleteReservation(idUtilisateur, idSortie);

            if (result)
            {
                return NoContent(); // Retourne 204 No Content si la suppression est réussie
            }
            else
            {
                return BadRequest("La réservation n'a pas pu être supprimée."); // Retourne 400 Bad Request si la suppression échoue
            }
        }



    }
}
