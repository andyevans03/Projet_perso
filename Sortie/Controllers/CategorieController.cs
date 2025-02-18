using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using System.Net;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorieController : ControllerBase
    {
        private readonly ICategorieService CategorieService;
        private readonly IConfiguration Configuration;

        public CategorieController(ICategorieService CategorieService, IConfiguration configuration)
        {
            this.CategorieService = CategorieService;
            this.Configuration = configuration;
        }

        // GET: api/<UserController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategorieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<CategorieDto>>> GetAll()
        {
            var list = await this.CategorieService.GetAll();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<CategorieDto>> GetById(int id)
        {
            var categorie = await this.CategorieService.GetById(id);
            if (categorie == null)
            {
                return NotFound(); // Retourne un 404 si la cat�gorie n'existe pas
            }
            return Ok(categorie);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> DeleteCategorie(int id)
        {
            var categorie = await this.CategorieService.DeleteCategorie(id);
            if (!categorie)
            {
                return NotFound();
            }
            return Ok(categorie);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> CreateCategorie([FromQuery]String titre)
        {
            var categorie = await this.CategorieService.CreateCategorie(titre);
            if (!categorie)
            {
                return NotFound();
            }
            return Ok(categorie);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult> ModifyCategorie([FromQuery]String titre, int id)
        {
            var categorie = await this.CategorieService.ModifyCategorie(titre, id);
            if (!categorie)
            {
                return NotFound();
            }
            return Ok(categorie);
        }

        


    }
}
