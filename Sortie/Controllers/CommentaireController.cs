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

        [HttpGet("sortie/{id}")]
        [ProducesResponseType(typeof(IEnumerable<CommentaireDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<CommentaireDto>>> GetCommentaireBySortie(int id)
        {
            var list = await this.CommentaireService.GetCommentaireBySortie(id);
            return Ok(list);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> CreateCommentaire(CommentaireRequest commentaire)
        {
                if (commentaire == null || string.IsNullOrWhiteSpace(commentaire.Contenu))
                {
                    return BadRequest("Le commentaire est invalide.");
                }

                var query = await this.CommentaireService.CreateCommentaire(commentaire);
                if (query == null)
                {
                    return NotFound();
                }
                return Ok(query);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<CategorieDto>> ModifyCommentaire(int id, String contenu)
        {
                if (contenu == null || string.IsNullOrWhiteSpace(contenu))
                {
                    return BadRequest("Le commentaire est invalide.");
                }

                var query = await this.CommentaireService.ModifyCommentaire(id, contenu);
                if (query == null)
                {
                    return NotFound();
                }
                return Ok();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<CategorieDto>> DeleteCommentaire(int id)
        {
                var query = await this.CommentaireService.DeleteCommentaire(id);
                if (!query)
                {
                    return NotFound();
                }
                return Ok();
        }

        [HttpGet("recents")]
        [ProducesResponseType(typeof(IEnumerable<CommentaireDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<IEnumerable<CommentaireDto>>> GetCommentairesRecents()
        {

            var commentaires = await this.CommentaireService.GetCommentairesRecents();
            if (commentaires == null)
            {
                return NotFound();
            }
            return Ok(commentaires);
        }


    }
}
