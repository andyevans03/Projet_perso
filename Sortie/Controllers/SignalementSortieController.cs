using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System.Net;

namespace Sortie.API.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class SignalementSortieController : ControllerBase
    {
        private readonly ISignalementSortieService SignalementSortieService;
        private readonly IConfiguration Configuration;

        public SignalementSortieController(ISignalementSortieService SignalementSortieService, IConfiguration configuration)
        {
            this.SignalementSortieService = SignalementSortieService;
            this.Configuration = configuration;
        }

        // GET: api/<SignalementSortieController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SignalementSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SignalementSortieDto>>> GetAll()
        {
            var list = await this.SignalementSortieService.GetAll();
            return Ok(list);
        }

        // Obtenir un signalement de sortie par son id
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SignalementSortieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<SignalementSortieDto>> GetById(int id)
        {
            var signalementSortie = await this.SignalementSortieService.GetById(id);
            if (signalementSortie == null)
            {
                return NotFound();
            }
            return Ok(signalementSortie);
        }

        // Créer un nouveau signalement de sortie
        // POST: api/<SignalementSortieController>
        [HttpPost]
        [ProducesResponseType(typeof(SignalementSortieDto), (int)HttpStatusCode.Created)]
        public async Task<ActionResult<SignalementSortieDto>> Create([FromBody] SignalementSortieDto signalementSortieDto)
        {
            if (signalementSortieDto == null)
            {
                return BadRequest("Données invalides.");
            }

            try{
                var createdSignalementSortie = await this.SignalementSortieService.Create(signalementSortieDto);
                return CreatedAtAction(nameof(GetAll), new { id = createdSignalementSortie.Id }, createdSignalementSortie);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Conflict)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(SignalementSortieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<SignalementSortieDto>> UpdateSignalement(int id)
        {
            
            var query = await this.SignalementSortieService.UpdateSignalement(id);
            if (query == null)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPatch("{id}/supprimersortie")]
        [ProducesResponseType(typeof(SignalementSortieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<SignalementSortieDto>> DeleteSortie(int id)
        {
            var query = await this.SignalementSortieService.DeleteSortie(id);
            if (query == null)
            {
                return NotFound();
            }
            return Ok();
        }

    }
}
