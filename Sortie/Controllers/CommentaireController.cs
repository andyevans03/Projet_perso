using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentaireController : ControllerBase
    {
        private readonly ICommentaireService CommentaireService;
        private readonly IConfiguration Configuration;

        public CommentaireController(ICommentaireService CommentaireService, IConfiguration configuration)
        {
            this.CommentaireService = CommentaireService;
            this.Configuration = configuration;
        }

        // GET: api/<CommentaireController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CommentaireDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<CommentaireDto>>> GetAll()
        {
            var list = await this.CommentaireService.GetAll();
            return Ok(list);
        }
    }
}
