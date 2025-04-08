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

        [HttpPost]
        [ProducesResponseType(typeof(CategorieDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<CategorieDto>> Create([FromBody] CategorieDto categorieDto)
        {
            if (categorieDto == null || string.IsNullOrWhiteSpace(categorieDto.Titre))
            {
                return BadRequest("Donn�es invalides.");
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
                return BadRequest("Donn�es invalides.");
            }

            //// V�rification des droits d�acc�s (Admin uniquement)
            //var userRole = User.FindFirst("role")?.Value;
            //if (userRole != "Admin")
            //{
            //    return Forbid(); // Retourne 403 si l'utilisateur n'est pas admin
            //}

            var updatedCategorie = await this.CategorieService.Update(id, categorieDto);
            if (updatedCategorie == null)
            {
                return NotFound($"Cat�gorie avec ID {id} non trouv�e.");
            }

            return Ok(updatedCategorie);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
        public async Task<IActionResult> Delete(int id)
        {
            //// V�rification des droits d�acc�s (Admin uniquement)
            //var userRole = User.FindFirst("role")?.Value;
            //if (userRole != "Admin")
            //{
            //    return Forbid(); // Retourne 403 si l'utilisateur n'est pas admin
            //}

            var success = await this.CategorieService.DeleteAsync(id);
            if (!success)
            {
                return NotFound($"Cat�gorie avec ID {id} non trouv�e.");
            }

            return NoContent();
        }


        


    }
}
