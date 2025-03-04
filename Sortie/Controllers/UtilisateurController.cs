using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UtilisateurController : ControllerBase
    {
        private readonly IUtilisateurService UtilisateurService;
        private readonly IConfiguration Configuration;

        public UtilisateurController(IUtilisateurService UtilisateurService, IConfiguration configuration)
        {
            this.UtilisateurService = UtilisateurService;
            this.Configuration = configuration;
        }

        // GET: api/<UtilisateurController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<UtilisateurDto>>> GetAll()
        {
            var list = await this.UtilisateurService.GetAll();
            return Ok(list);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UtilisateurDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<UtilisateurDto>> GetById(int id)
        {
            var Utilisateur = await this.UtilisateurService.GetById(id);
            if (Utilisateur == null)
            {
                return NotFound();
            }
            return Ok(Utilisateur);
        }



        //[HttpPost("login")]
        //public async Task<IActionResult> LoginAsync(LoginEntity login)
        //{
        //    var Utilisateur = await UtilisateurService.AuthenticateUtilisateur(login);
        //    if (user != null)
        //    {
        //        var token = GenerateJwtToken(user);
        //        return Ok(new { token, user });
        //    }
        //    else
        //    {
        //        return Unauthorized();
        //    }
        //}

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateUtilisateur(int id, [FromBody] UtilisateurDto utilisateur)
        {
            utilisateur.Id = id;
            var updated = await this.UtilisateurService.UpdateAsync(utilisateur);
            return updated ? NoContent() : NotFound();
        }

        private string GenerateJwtToken(UtilisateurDto user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:SecretKey"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: Configuration["Jwt:Issuer"],
                audience: Configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> ArchiverUtilisateur(int id)
        {
            var utilisateur = await this.UtilisateurService.GetById(id);
            if (utilisateur == null)
            {
                return NotFound("Utilisateur non trouvé.");
            }

            utilisateur.StatutUtilisateur = "Archivé";
            var updated = await this.UtilisateurService.UpdateAsync(utilisateur);

            return updated ? NoContent() : StatusCode(500, "Erreur lors de l'archivage.");
        }

    }
}
