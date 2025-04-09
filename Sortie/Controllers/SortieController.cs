using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
using Sortie.Domain.Enums;
using System.Net;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Sortie.Application.Usecases;
using Sortie.Application.Dtos;

namespace Sortie.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SortieController : ControllerBase
    {
        private readonly ISortieService SortieService;
        private readonly IParticipationService ParticipationService;
        private readonly IConfiguration Configuration;
        private readonly IMediator Mediator;

        public SortieController(ISortieService sortieService, IParticipationService ParticipationService, IConfiguration configuration, IMediator mediator)
        {
            this.SortieService = sortieService;
            this.ParticipationService = ParticipationService;
            this.Configuration = configuration;
            this.Mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        // GET: api/<SortieController>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SortieDto>>> GetAll()
        {
            var list = await this.SortieService.GetAll();
            return Ok(list);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SortieDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<SortieDto>> GetById(int id)
        {
            var sortie = await this.SortieService.GetById(id);
            if (sortie == null)
            {
                return NotFound();
            }
            return Ok(sortie);
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SortieDto>>> GetSortiesByFiltres([FromQuery] FiltreSortie filtres)
        {
            var list = await this.SortieService.GetSortiesByFiltres(filtres);
            return Ok(list);
        }


        // Retourner toutes les réservations sur une sortie
        // GET: api/<SortieController>/{id}/reservation
        [HttpGet("{id}/reservation")]
        [ProducesResponseType(typeof(IEnumerable<ParticipationDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<IList<ParticipationDto>>> GetReservations(int id)
        {
            var list = await this.SortieService.GetReservations(id);

            if (list == null || !list.Any())
            {
                return NotFound();
            }

            return Ok(list);
        }

        [HttpGet("{id}/participants")]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Administrateur,Modérateur")]
        [ProducesResponseType(typeof(IEnumerable<UtilisateurDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<IList<UtilisateurDto>>> GetParticipants(int id)
        {
            var participants = await this.SortieService.GetParticipants(id);
            if (participants == null || !participants.Any())
            {
                return NotFound();
            }
            return Ok(participants);
        }
        [HttpGet("{id}/organisateur")]
        [ProducesResponseType(typeof(UtilisateurDto), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<UtilisateurDto>> GetOrganisateur(int id)
        {
            var sortie = await this.SortieService.GetById(id);
            if (sortie == null || sortie.IdUtilisateurNavigation == null)
            {
                return NotFound();
            }
            return Ok(sortie.IdUtilisateurNavigation);
        }
        [HttpGet("{id}/tags")]
        [ProducesResponseType(typeof(IEnumerable<TagDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<IList<TagDto>>> GetTags(int id)
        {
            var sortie = await this.SortieService.GetById(id);
            if (sortie == null || sortie.Tags == null || !sortie.Tags.Any())
            {
                return NotFound();
            }
            return Ok(sortie.Tags);
        }

        [HttpPost("{idSortie}/reserver/{idUtilisateur}")]
        [ProducesResponseType(typeof(ParticipationDto), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<ParticipationDto>> ReserverSortie(int idSortie, int idUtilisateur)
        {
            var participation = await ParticipationService.ReserverSortie(idSortie, idUtilisateur);

            if (participation == null)
            {
                return BadRequest("Impossible d'effectuer la réservation.");
            }

            return CreatedAtAction(nameof(ReserverSortie), new { id = participation.IdSortie }, participation);
        }


        [HttpDelete("api/sorties/{idSortie}/reserver/{idUtilisateur}")]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.NoContent)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult> DeleteReservation(int idSortie, int idUtilisateur)
        {
            var result = await this.SortieService.DeleteReservation(idUtilisateur, idSortie);

            if (result)
            {
                return Ok(new { message = "La participation a été supprimée avec succès." });
            }
            else
            {
                return BadRequest("La réservation n'a pas pu être supprimée.");
            }
        }

        [HttpGet("recent/{lastDays}")]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<SortieDto>>> GetRecentSorties(int lastDays)
        {
            if (lastDays <= 0)
            {
                return BadRequest("Le nombre de jours doit être supérieur à zéro.");
            }

            var sorties = await this.SortieService.GetRecentSorties(lastDays);
            return Ok(sorties);
        }


        [HttpPost("creerSortie")]
        public async Task<IActionResult> CreerSortie([FromBody] CreationSortieDto sortieDto)
        {
            if (sortieDto == null)
            {
                return BadRequest("Les données de la sortie ne peuvent pas être null.");
            }

            // Créer la commande pour la création de la sortie
            var command = new CreationSortieCommand
            {
                SortieDto = sortieDto
            };

            try
            {
                // Envoyer la commande au médiateur
                bool creationReussie = await this.Mediator.Send(command);

                // Vérifier si la création a réussi ou échoué
                if (creationReussie)
                {
                    return Ok("La sortie a été créée avec succès.");
                }
                else
                {
                    return BadRequest("Problème au niveau de l'insertion.");
                }
            }
            catch (ApplicationException ex)
            {
                // Gestion des erreurs spécifiques
                return BadRequest(ex.Message);  // Message spécifique de l'erreur levée
            }
            catch (Exception ex)
            {
                // Gestion des erreurs générales
                return StatusCode(500, $"Erreur interne: {ex.Message}");
            }
        }

        [HttpGet("sortie/{id}")]
        public async Task<ActionResult<SortieDto>> GetSortieById(int id)
        {
            var sortie = await SortieService.GetSortieById(id);
            if (sortie == null)
            {
                return NotFound();
            }
            return Ok(sortie);
        }


        [HttpPatch("{id}/ModificationSortie")]
        public async Task<IActionResult> UpdateSortie(int id, [FromBody] UpdateSortieDto sortieDto)
        {
            if (sortieDto == null)
            {
                return BadRequest("Les données de la sortie sont invalides.");
            }

            try
            {
                // Créez une instance de UpdateSortieCommand avec les arguments requis
                var command = new UpdateSortieCommand(id, sortieDto);

                // Envoyez la commande via MediatR
                var result = await Mediator.Send(command);

                if (result)
                {
                    return Ok($"Sortie {id} mise à jour avec succès.");
                }

                return NotFound($"Erreur lors de la mise à jour de la sortie {id}.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Une erreur interne est survenue.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SupprimerSortieBrouillon(int id)
        {
            var result = await this.SortieService.SupprimerBrouillonsAsync(id);
            if (result)
                return Ok();  // Suppression réussie
            else
                return NotFound();  // Sortie non trouvée
        }


        [HttpPost("{id}/enregistrer-brouillon")]
        public async Task<IActionResult> EnregistrerBrouillon(int id)
        {
            var result = await this.SortieService.EnregistrerBrouillonAsync(id);
            if (result)
                return Ok();  // Statut changé avec succès
            else
                return NotFound();  // Sortie non trouvée
        }

        [HttpPost("{id}/publier")]
        public async Task<IActionResult> PublierSortie(int id)
        {
            var result = await this.SortieService.PublierSorties(id);
            if (result)
                return Ok();
            else
                return NotFound();
        }

        [HttpPut("{id}/changer-statut")]
        public async Task<IActionResult> ChangerStatut(int id, [FromBody] StatutSortieEnum statut)
        {
            var resultat = await this.SortieService.ChangerStatutAsync(id, statut);

            if (resultat == null)
                return NotFound();

            return NoContent();
        }

        [HttpGet("search/title")]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IEnumerable<SortieDto>>> SearchSortiesByTitle([FromQuery] string title)
        {
            if (string.IsNullOrEmpty(title))
            {
                return BadRequest("Title query cannot be empty.");
            }

            var sorties = await this.SortieService.SearchSortiesByTitle(title);
            return Ok(sorties);
        }


        [HttpGet("search/description")]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IEnumerable<SortieDto>>> SearchSortiesByDescription([FromQuery] string description)
        {
            if (string.IsNullOrEmpty(description))
            {
                return BadRequest("Description query cannot be empty.");
            }

            var sorties = await this.SortieService.SearchSortiesByDescription(description);
            return Ok(sorties);
        }

        [HttpGet("organisateur/{idUtilisateur}")]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        public async Task<ActionResult<IEnumerable<SortieDto>>> GetSortiesCreerParUtilisateur(int idUtilisateur)
        {

            var sorties = await this.SortieService.GetSortiesCreerParUtilisateur(idUtilisateur);
            return Ok(sorties);
        }


        [HttpGet("popular")]
        [ProducesResponseType(typeof(IEnumerable<SortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<SortieDto>>> GetPopularSorties([FromQuery] int top = 5)
        {
            var sorties = await this.SortieService.GetPopularSortiesAsync(5);
            return Ok(sorties);
        }

        [HttpGet("statistiques/categorie")]
        [ProducesResponseType(typeof(IEnumerable<CategorieStatDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<CategorieStatDto>>> GetSortiesParCategorie()
        {
            var stats = await this.SortieService.GetNombreSortiesParCategorie();
            return Ok(stats);
        }

        [HttpGet("{sortieId}/estReserveePar/{utilisateurId}")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<ActionResult<bool>> EstReserveeParUtilisateur(int sortieId, int utilisateurId)
        {
            try
            {
                var estReservee = await SortieService.EstReserveeParUtilisateur(sortieId, utilisateurId);
                return Ok(estReservee);
            }
            catch (Exception ex)
            {
                // Log l'erreur si nécessaire
                return StatusCode(StatusCodes.Status500InternalServerError, "Une erreur est survenue lors de la vérification de la réservation");
            }
        }


    }
}