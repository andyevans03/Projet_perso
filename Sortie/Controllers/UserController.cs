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
    public class UserController : ControllerBase
    {
        private readonly IUserService UserService;
        private readonly IConfiguration Configuration;

        public UserController(IUserService userService, IConfiguration configuration)
        {
            this.UserService = userService;
            this.Configuration = configuration;
        }

        // GET: api/<UserController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<UtilisateurDto>>> GetAll()
        {
            var list = await this.UserService.GetAll();
            return Ok(list);
        }



        //[HttpPost("login")]
        //public async Task<IActionResult> LoginAsync(LoginEntity login)
        //{
        //    var user = await UserService.AuthenticateUser(login);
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

        private string GenerateJwtToken(UtilisateurDto user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:SecretKey"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                    new Claim(ClaimTypes.NameIdentifier, user.IdUtilisateur.ToString()),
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

    }
}
