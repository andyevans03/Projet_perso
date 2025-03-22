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
    public class ContactController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        // POST: api/Contact/Ajouter
        [HttpPost]
        [ProducesResponseType(typeof(ContactDTO), (int)HttpStatusCode.Created)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]


        public async Task<IActionResult> Contacter([FromBody] ContactDTO contactDTO)
        {

            if (contactDTO == null)
            {
                return BadRequest("Les données de la sortie sont invalides.");
            }


            try
            {
                // Appeler la couche Application pour ajouter la sortie
                var Message = await this._contactService.Contacter(contactDTO);

                if (Message == null)
                {
                    return StatusCode(500, "L'ajout du contact a échoué.");
                }

                // Retourner le contact créé avec un statut 201 Created
                return CreatedAtAction(nameof(Contacter), new { id = Message.Id }, Message);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur du serveur : {ex.Message}");
            }
        }


    }





}
