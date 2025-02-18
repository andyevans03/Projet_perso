using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Infrastructure.Persistence.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SortieFavoriteController : ControllerBase
    {
        private readonly ISortieFavoriteService SortieFavoriteService;
        private readonly IConfiguration Configuration;

        public SortieFavoriteController(ISortieFavoriteService SortieFavoriteService, IConfiguration configuration)
        {
            this.SortieFavoriteService = SortieFavoriteService;
            this.Configuration = configuration;
        }

        // GET: api/<SortieFavoriteController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SortieFavoriteDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SortieFavoriteDto>>> GetAll()
        {
            var list = await this.SortieFavoriteService.GetAll();
            return Ok(list);
        }

        // Retourner toutes les sorties favorites d'un user 
        // GET: api/<SortieFavoriteController>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(IEnumerable<SortieFavoriteDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SortieFavoriteDto>>> GetAllById(int id)
        {
            var list = await this.SortieFavoriteService.GetAllById(id);
            return Ok(list);
        }

         // Créer une nouvelle sortie favorite
        // POST: api/<SortieFavoriteController>
        [HttpPost]
        [ProducesResponseType(typeof(SortieFavoriteDto), (int)HttpStatusCode.Created)]
        public async Task<ActionResult<SortieFavoriteDto>> Create([FromBody] SortieFavoriteDto sortieFavoriteDto)
        {
            if (sortieFavoriteDto == null)
            {
                return BadRequest("Donnees Invalide");
            }

            var createdSortieFavorite = await this.SortieFavoriteService.Create(sortieFavoriteDto);

            return CreatedAtAction(nameof(GetAllById), new { id = createdSortieFavorite.IdSortie}, createdSortieFavorite);
        }


    }
}
