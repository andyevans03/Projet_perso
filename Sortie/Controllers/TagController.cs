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
    public class TagController : ControllerBase
    {
        private readonly ITagService TagService;
        private readonly IConfiguration Configuration;

        public TagController(ITagService TagService, IConfiguration configuration)
        {
            this.TagService = TagService;
            this.Configuration = configuration;
        }

        // GET: api/<TagController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TagDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<TagDto>>> GetAll()
        {
            var list = await this.TagService.GetAll();
            return Ok(list);
        }
    }
}
