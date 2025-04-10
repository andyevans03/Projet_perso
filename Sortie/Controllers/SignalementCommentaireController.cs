using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System.Net;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignalementCommentaireController : ControllerBase
    {
        private readonly ISignalementCommentaireService SignalementCommentaireService;
        private readonly IConfiguration Configuration;

        public SignalementCommentaireController(ISignalementCommentaireService SignalementCommentaireService, IConfiguration configuration)
        {
            this.SignalementCommentaireService = SignalementCommentaireService;
            this.Configuration = configuration;
        }

        // GET: api/<UserController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SignalementCommentaireDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SignalementCommentaireDto>>> GetAll()
        {
            var list = await this.SignalementCommentaireService.GetAll();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SignalementCommentaireDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<SignalementCommentaireDto>> GetById(int id)
        {
            var signalementCom = await this.SignalementCommentaireService.GetById(id);
            if (signalementCom == null)
            {
                return NotFound();
            }
            return Ok(signalementCom);
        }

        [HttpPost]
        [ProducesResponseType(typeof(SignalementCommentaireDto), (int)HttpStatusCode.Created)]
        public async Task<ActionResult<SignalementCommentaireDto>> CreateSignalement([FromBody] SignalementCommentaireDto signalementCommentaire)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var signalement = await SignalementCommentaireService.Create(signalementCommentaire);
                return CreatedAtAction(nameof(GetById), new { id = signalement.Id }, signalement);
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

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(SignalementCommentaireDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<SignalementCommentaireDto>> UpdateSignalement(int id, String statut)
        {
            if (statut == null || string.IsNullOrWhiteSpace(statut))
            {
                return BadRequest("Le statut n'est pas valide.");
            }

            var query = await this.SignalementCommentaireService.UpdateSignalement(id, statut);
            if (query == null)
            {
                return NotFound();
            }
            return Ok();
        }

      
        [HttpPut("{id}/modifiercommentaire")]
        [ProducesResponseType(typeof(SignalementCommentaireDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<SignalementCommentaireDto>> UpdateCommentaire(int id, String content)
        {
            if (content == null || string.IsNullOrWhiteSpace(content))
            {
                return BadRequest("Le texte n'est pas valide.");
            }

            var query = await this.SignalementCommentaireService.UpdateCommentaire(id, content);
            if (query == null)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
