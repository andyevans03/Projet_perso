using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Enums;
using Sortie.Domain.Models;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using MediatR;
using Sortie.Application.Usecases;
using Sortie.Application.Dtos;
using Microsoft.Extensions.Logging;
namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UtilisateurController : ControllerBase
    {
        private readonly IUtilisateurService UtilisateurService;
        private readonly IConfiguration Configuration;
        private readonly ILogger<UtilisateurController> _logger;
        private readonly IMediator Mediator;

        public UtilisateurController(IUtilisateurService UtilisateurService, IConfiguration configuration, IMediator mediator, ILogger<UtilisateurController> logger)
        {
            this.UtilisateurService = UtilisateurService;
            _logger = logger;

            this.Configuration = configuration;
            this.Mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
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

        [HttpPatch("{id}/mail")]
        [ProducesResponseType(typeof(UtilisateurDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<UtilisateurDto>> ChangeMail(int id, string mail, string mailConfirme)
        {
            if (!mail.Equals(mailConfirme, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Les adresses e-mail ne correspondent pas.");
            }

            var changeMail = await this.UtilisateurService.ChangeMail(id, mail);

            if (changeMail == null)
            {
                return NotFound($"Utilisateur avec ID {id} non trouvé.");
            }
            return Ok(changeMail);

        }

        [HttpPost("Création Utilisateurs")]
        public async Task<IActionResult> CreateUser([FromBody] UtilisateurDto utilisateurDto)
        {

            if (utilisateurDto == null)
            {
                return BadRequest("Les données de la sortie sont invalides.");
            }



            try
            {
                // Appeler la couche Application pour ajouter la sortie
                var createdUser = await this.UtilisateurService.AddUser(utilisateurDto);

                // Retourner l'utilisateur créé avec un code HTTP 201 (Created)
                return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Erreur lors de l'enregistrement : {ex.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur du serveur : {ex.Message}");
            }
        }

        [HttpPut("{id}/MAJ USER")]
        public async Task<IActionResult> UpdateUtilisateur(int id, [FromBody] UtilisateurDto utilisateurDto)
        {
            try
            {
                // Vérification que l'ID dans l'URL correspond à celui du DTO
                if (id != utilisateurDto.Id)
                {
                    _logger.LogWarning($"L'ID dans l'URL ({id}) ne correspond pas à celui du DTO ({utilisateurDto.Id}).");
                    return BadRequest("L'ID fourni dans l'URL ne correspond pas à celui de l'utilisateur.");
                }

                // Appel du service pour mettre à jour l'utilisateur
                var result = await this.UtilisateurService.UpdateUser(utilisateurDto);

                if (!result)
                {
                    _logger.LogWarning($"Utilisateur avec l'ID {id} non trouvé.");
                    return NotFound($"Utilisateur avec l'ID {id} non trouvé.");
                }

                // Mise à jour réussie
                _logger.LogInformation($"Utilisateur avec l'ID {id} mis à jour avec succès.");
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                // Gestion de l'exception où l'utilisateur n'est pas trouvé
                _logger.LogWarning($"Utilisateur non trouvé : {ex.Message}");
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                // Gestion des erreurs de validation ou d'arguments
                _logger.LogWarning($"Argument invalide : {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // Log des erreurs inattendues
                _logger.LogError($"Erreur interne lors de la mise à jour de l'utilisateur : {ex.Message}");
                return StatusCode(500, "Une erreur est survenue.");
            }
        }


        [HttpGet("{id}/sorties_Participées")]
        public async Task<IActionResult> GetSortiesUtilisateur(int id)
        {
            var sorties = await this.UtilisateurService.GetSortiesUtilisateur(id);

            if (sorties == null || !sorties.Any())
            {
                return NotFound(new { message = "Cet utilisateur ne participe à aucune sortie." });
            }
            return Ok(sorties);
        }

        [HttpPatch("{id}/mot-de-passe")]
        [ProducesResponseType(typeof(UtilisateurDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<UtilisateurDto>> ChangePassword(int id, string oldpassword, string newpassword)
        {
            var changePassword = await this.UtilisateurService.ChangePassword(id, oldpassword, newpassword);
            if (changePassword == null)
            {
                return BadRequest("Utilisateur non trouvé ou mot de passe incorrect.");
            }
            return Ok(changePassword);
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
        //[HttpPost("{id}/block")]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //[ProducesResponseType((int)HttpStatusCode.NotFound)]
        //public async Task<ActionResult<UtilisateurDto>> BlockUser(int id)
        //{
        //  var utilisateur = await this.UtilisateurService.GetById(id);
        //if (utilisateur == null)
        //  return NotFound();

        //await this.UtilisateurService.BlockUser(id);
        //return Ok();
        //}

        //Recherche de Modérateurs par Nom/Prénom
        [HttpGet("search-moderator")]
        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public async Task<ActionResult<IList<UtilisateurDto>>> SearchModerators(
        [FromQuery] string? search)
        {
            // Vérifier si l'utilisateur est un Administrateur
            //var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            //if (userRole != "Administrateur")
            //{
            //    return Unauthorized("Accès réservé aux administrateurs.");
            //}

            // Appel du service pour récupérer les modérateurs filtrés
            var moderators = await UtilisateurService.GetModeratorsBySearch(search);
            return Ok(moderators);
        }


        [HttpPatch("{id}/bloquer")]
        [ProducesResponseType(typeof(UtilisateurDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<UtilisateurDto>> BloquerUtilisateur(int id)
        {
            var bloquerUser = await this.UtilisateurService.BloquerUtilisateur(id);
            if (bloquerUser == null)
            {
                return NotFound($"Utilisateur avec ID {id} non trouvé.");
            }
            return Ok(bloquerUser);

        }


        [HttpPatch("{id}/debloquer")]
        [ProducesResponseType(typeof(UtilisateurDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<UtilisateurDto>> DebloquerUtilisateur(int id)
        {
            var debloquerUser = await this.UtilisateurService.DebloquerUtilisateur(id);
            if (debloquerUser == null)
            {
                return NotFound($"Utilisateur avec ID {id} non trouvé.");
            }
            return Ok(debloquerUser);

        }


        [HttpGet("moderators")]
        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<IEnumerable<UtilisateurDto>>> GetModerators()
        {
            var moderators = await this.UtilisateurService.GetModerators();

            if (moderators == null || !moderators.Any())
            {
                return NotFound("No moderators found.");
            }

            return Ok(moderators);
        }

        [HttpGet("moderators/{id}")]
        [ProducesResponseType(typeof(UtilisateurDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<UtilisateurDto>> GetModeratorById(int id)
        {
            var moderator = await this.UtilisateurService.GetModeratorById(id);
            if (moderator == null)
            {
                return NotFound();
            }
            return Ok(moderator);
        }


        [HttpPut("moderators/{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateModerator(int id, [FromBody] UtilisateurDto updatedModerator)
        {
            var success = await this.UtilisateurService.UpdateModerator(id, updatedModerator);

            if (!success)
            {
                return NotFound();
            }

            return NoContent(); // 204 No Content response
        }


        [HttpDelete("moderators/{id}")]
        [ProducesResponseType((int)HttpStatusCode.NoContent)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeleteModerator(int id)
        {
            var success = await this.UtilisateurService.DeleteModerator(id);

            if (!success)
            {
                return NotFound();
            }

            return NoContent(); // 204 No Content response
        }

        // Permet de filtrer les modérateurs par date d'embauche 
        [HttpGet("Moderator-filter-by-date")]
        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IList<UtilisateurDto>>> FilterModeratorsByDate(
        [FromQuery] DateTime? dateEmbaucheMin,
        [FromQuery] DateTime? dateEmbaucheMax)
        {
            if (!dateEmbaucheMin.HasValue || !dateEmbaucheMax.HasValue)
            {
                return BadRequest("Les dates de début et de fin doivent être fournies.");
            }

            var moderators = await UtilisateurService.FilterModeratorsByDate(dateEmbaucheMin.Value, dateEmbaucheMax.Value);
            return Ok(moderators);
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> ArchiverUtilisateur(int id)
        {
            var success = await this.UtilisateurService.ArchiverUtilisateur(id);

            if (!success)
                return NotFound(new { message = "Utilisateur non trouvé." });

            return Ok(new { message = "Utilisateur archivé avec succès." });
        }



    }
}
