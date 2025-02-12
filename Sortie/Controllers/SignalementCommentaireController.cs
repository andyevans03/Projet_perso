using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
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
    }
}
