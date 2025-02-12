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
    public class NoterSortieController : ControllerBase
    {
        private readonly INoterSortieService NoterSortieService;
        private readonly IConfiguration Configuration;

        public NoterSortieController(INoterSortieService NoterSortieService, IConfiguration configuration)
        {
            this.NoterSortieService = NoterSortieService;
            this.Configuration = configuration;
        }

        // GET: api/<UserController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<NoterSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<NoterSortieDto>>> GetAll()
        {
            var list = await this.NoterSortieService.GetAll();
            return Ok(list);
        }
    }
}
