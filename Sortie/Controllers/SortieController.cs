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
        private readonly IConfiguration Configuration;

        public SortieController(ISortieService sortieService, IConfiguration configuration)
        {
            this.SortieService = sortieService;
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

        
    }
}
