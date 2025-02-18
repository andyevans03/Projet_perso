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
                return NotFound(); // Retourne un 404 si la catï¿½gorie n'existe pas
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

        [HttpPost]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<CategorieDto>> Create([FromBody] CategorieDto categorieDto)
        {
            if (categorieDto == null || string.IsNullOrWhiteSpace(categorieDto.Titre))
            {
                return BadRequest("Données invalides.");
            }

            var createdCategorie = await this.CategorieService.CreateAsync(categorieDto);
            return CreatedAtAction(nameof(GetById), new { id = createdCategorie.Id }, createdCategorie);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        public async Task<ActionResult<CategorieDto>> Update(int id, [FromBody] CategorieDto categorieDto)
        {
            if (categorieDto == null || string.IsNullOrWhiteSpace(categorieDto.Titre))
            {
                return BadRequest("Données invalides.");
            }

            //// Vérification des droits d’accès (Admin uniquement)
            //var userRole = User.FindFirst("role")?.Value;
            //if (userRole != "Admin")
            //{
            //    return Forbid(); // Retourne 403 si l'utilisateur n'est pas admin
            //}

            var updatedCategorie = await this.CategorieService.Update(id, categorieDto);
            if (updatedCategorie == null)
            {
                return NotFound($"Catégorie avec ID {id} non trouvée.");
            }

            return Ok(updatedCategorie);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        public async Task<IActionResult> Delete(int id)
        {
            //// Vérification des droits d’accès (Admin uniquement)
            //var userRole = User.FindFirst("role")?.Value;
            //if (userRole != "Admin")
            //{
            //    return Forbid(); // Retourne 403 si l'utilisateur n'est pas admin
            //}

            var success = await this.CategorieService.DeleteAsync(id);
            if (!success)
            {
                return NotFound($"Catégorie avec ID {id} non trouvée.");
            }

            return NoContent();
        }





    }
}
