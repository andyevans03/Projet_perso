using Microsoft.AspNetCore.Mvc;
using Sortie.Application;
using Sortie.Domain.Entities;
using Sortie.Domain.Models;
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

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<NoterSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<NoterSortieDto>>> GetAll()
        {
            var list = await this.NoterSortieService.GetAll();
            return Ok(list);
        }

        [HttpGet("utilisateur/{idUtilisateur}/notes")]
        [ProducesResponseType(typeof(IEnumerable<NoterSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<SortieDto>>> GetSortiesNoterParUtilisateur(int idUtilisateur)
        {
            var sorties = await this.NoterSortieService.GetSortiesNoterParUtilisateur(idUtilisateur);
            return Ok(sorties);
        }

        [HttpGet("sortie/{idSortie}/noteurs")]
        [ProducesResponseType(typeof(IEnumerable<NoterSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IList<UtilisateurDto>>> GetNoteursDeSortie(int idSortie)
        {
            var noteursSorties = await this.NoterSortieService.GetNoteursDeSortie(idSortie);
            return Ok(noteursSorties);
        }

        [HttpPost]
        [ProducesResponseType(typeof(IEnumerable<NoterSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<NoterSortieDto>> CreateNoteSortie([FromBody] NoterSortieDto note)
        {
            var noteSortie = await this.NoterSortieService.CreateNoteSortie(note);
            return Ok(noteSortie);
        }

        [HttpPut]
        [ProducesResponseType(typeof(IEnumerable<NoterSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<NoterSortieDto>> ModifyNoteSortie([FromBody] NoterSortieDto note)
        {
            var noteSortie = await this.NoterSortieService.ModifyNoteSortie(note);
            return Ok(noteSortie);
        }

        [HttpDelete("sortie/{idSortie}/utilisateur/{idUtilisateur}/suppression")]
        [ProducesResponseType(typeof(IEnumerable<NoterSortieDto>), (int)HttpStatusCode.OK)]
        public async Task<bool> DeleteNoteSortie(int idSortie, int idUtilisateur)
        {
            var sorties = await this.NoterSortieService.DeleteNoteSortie(idSortie, idUtilisateur);
            return sorties;
        }
    }
}
