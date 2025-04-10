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
using Google.Apis.Auth;
using Sortie.Application.Services;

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

        private readonly TokenService _tokenService;

        public UtilisateurController(IUtilisateurService UtilisateurService, IConfiguration configuration, IMediator mediator, ILogger<UtilisateurController> logger, TokenService tokenService)
        {
            this.UtilisateurService = UtilisateurService;
            _logger = logger;
            _tokenService = tokenService;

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

        [HttpPost("register")]
        public async Task<IActionResult> CreerUtilisateur([FromBody] CreationUtilisateurDto utilisateurDto)
        {
            if (utilisateurDto == null)
            {
                return BadRequest(new
                {
                    success = false,
                    errorType = "VALIDATION_ERROR",
                    message = "Les données de l'utilisateur ne peuvent pas être null."
                });
            }

            try
            {
                var command = new CreationUtilisateurCommand { UtilisateurDto = utilisateurDto };
                bool creationReussie = await this.Mediator.Send(command);

                return creationReussie
                    ? Ok(new { success = true, message = "L'utilisateur a été créé avec succès." })
                    : BadRequest(new
                    {
                        success = false,
                        errorType = "INSERT_ERROR",
                        message = "Problème au niveau de l'insertion."
                    });
            }
            catch (ArgumentException ex)  // Pour les erreurs de validation métier
            {
                return BadRequest(new
                {
                    success = false,
                    errorType = "VALIDATION_ERROR",
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    errorType = "SERVER_ERROR",
                    message = $"Erreur interne: {ex.Message}"
                });
            }
        }

        [HttpPost("google")]
        public async Task<IActionResult> LoginWithGoogle([FromBody] GoogleAuthDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Token))
            {
                return BadRequest("Token Google manquant.");
            }

            try
            {
                // Valider le token Google et récupérer les informations de l'utilisateur
                var payload = await GoogleJsonWebSignature.ValidateAsync(dto.Token);

                // Utiliser le service pour créer ou récupérer l'utilisateur
                var utilisateurDto = await this.UtilisateurService.CreateFromGoogleAsync(payload);

                // Retourner un code HTTP 200 OK avec les données de l'utilisateur
                return Ok(utilisateurDto);
            }
            catch (InvalidJwtException ex)
            {
                return Unauthorized($"Erreur d'authentification avec Google : {ex.Message}");
            }
        }

        [HttpPatch("{id}/ModificationUser")]
        public async Task<IActionResult> UpdateUtilisateur(int id, [FromBody] UpdateUtilisateurDto utilisateurDto)
        {
            if (utilisateurDto == null)
            {
                return BadRequest("Les données de l'utilisateur sont invalides.");
            }

            try
            {

                var command = new UpdateUtilisateurCommand(id, utilisateurDto);

                // Utilisation de MediatR pour envoyer la commande de mise à jour partielle
                var result = await this.Mediator.Send(command);

                if (result)
                {
                    return Ok($"Utilisateur {id} mis à jour avec succès.");
                }

                return NotFound($"Erreur lors du remplissage");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la mise à jour partielle de l'utilisateur {id}: {ex.Message}");
                return StatusCode(500, "Une erreur interne est survenue.");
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

       // Dans UtilisateurController.cs, modifiez la méthode LoginAsync
[HttpPost("login")]
public async Task<IActionResult> LoginAsync(LoginEntity login)
{
    var utilisateur = await UtilisateurService.AuthenticateUtilisateur(login);

    if (utilisateur != null)
    {
        // Debug: Vérifier le rôle de l'utilisateur avant de générer le token
        _logger.LogInformation($"Login réussi pour {utilisateur.Email} avec le rôle: {utilisateur.StatutUtilisateur}");
        
        // Generate JWT token
        var token = GenerateJwtToken(utilisateur);
        
        // Debug: Décoder le token pour vérifier
        var handler = new JwtSecurityTokenHandler();
        var decodedToken = handler.ReadJwtToken(token);
        var roleClaim = decodedToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        _logger.LogInformation($"Token généré avec rôle: {roleClaim?.Value}");

        return Ok(new
        {
            token = token,
            user = new
            {
                id = utilisateur.Id,
                email = utilisateur.Email,
                nom = utilisateur.Nom,
                prenom = utilisateur.Prenom,
                role = utilisateur.StatutUtilisateur // Inclure le rôle dans la réponse
            }
        });
    }
    else
    {
        return Unauthorized(new
        {
            error = "Email ou mot de passe incorrect"
        });
    }
}

        private string GenerateJwtToken(UtilisateurDto user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:SecretKey"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Role, user.StatutUtilisateur)  // Assuming StatutUtilisateur is the role
            };

            var token = new JwtSecurityToken(
                issuer: Configuration["Jwt:Issuer"],
                audience: Configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(20),// se deconnecte dans 20 min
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

        [HttpGet("par-date")]

        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IEnumerable<UtilisateurDto>>> GetUtilisateursParDate(
    [FromQuery] DateTime? date_debut, [FromQuery] DateTime? date_fin)
        {
            if (!date_debut.HasValue || !date_fin.HasValue)
            {
                return BadRequest("Les dates de début et de fin sont obligatoires.");
            }

            var utilisateurs = await UtilisateurService.GetUtilisateursParDate(date_debut.Value, date_fin.Value);
            return Ok(utilisateurs);
        }

        [HttpGet("searchByName")]
        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IEnumerable<UtilisateurDto>>> GetUsersByName([FromQuery] string nom)
        {
            if (string.IsNullOrWhiteSpace(nom))
            {
                return BadRequest("Le nom est obligatoire pour la recherche.");
            }

            var users = await this.UtilisateurService.GetUsersByName(nom);
            return Ok(users);

        }

        [HttpPut("{id}/restaurer")]
        public async Task<IActionResult> RestaurerUtilisateur(int id)
        {
            var result = await this.UtilisateurService.RestaurerUtilisateurAsync(id);

            if (!result)
            {
                return BadRequest(new { message = "Utilisateur introuvable ou non restaurable." });
            }

            return Ok(new { message = "Utilisateur restauré avec succès." });
        }




    }
}
