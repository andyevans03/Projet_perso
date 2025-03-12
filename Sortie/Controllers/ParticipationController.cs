using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System.Net;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipationController : ControllerBase
    {
        private readonly IParticipationService ParticipationService;
        private readonly IConfiguration Configuration;

        public ParticipationController(IParticipationService ParticipationService, IConfiguration configuration)
        {
            this.ParticipationService = ParticipationService;
            this.Configuration = configuration;
        }

        // GET: api/<UserController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ParticipationDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<ParticipationDto>>> GetAll()
        {
            var list = await this.ParticipationService.GetAll();
            return Ok(list);
        }

        [HttpPost("{idSortie}/{idUtilisateur}/decision")]
        [ProducesResponseType(typeof(IEnumerable<ParticipationDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<ParticipationDto>>> DecideParticipationSortie(int idSortie, int idUtilisateur, [FromBody] bool decision)
        {
            var list = await this.ParticipationService.DecideParticipationSortie(idSortie, idUtilisateur, decision);
            return Ok(list);
        }
    }
}
