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
    }
}
