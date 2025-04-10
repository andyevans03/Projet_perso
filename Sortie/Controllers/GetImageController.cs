using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.StaticFiles;
using Sortie.Infrastructure.Persistence.Entities; // Remplacez par votre namespace réel
using Sortie.Application.Dtos; // Remplacez par votre namespace réel
using Microsoft.AspNetCore.Authorization;

namespace YourNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImagesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly M1i2425DbContext _context;
        private readonly ILogger<ImagesController> _logger;

        public ImagesController(
            IWebHostEnvironment env,
            M1i2425DbContext context,
            ILogger<ImagesController> logger)
        {
            _env = env;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Récupère les métadonnées des images pour une sortie spécifique
        /// </summary>
        [HttpGet("sortie/{sortieId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSortieImages(int sortieId)
        {
            try
            {
                var sortie = await _context.Sorties
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == sortieId);

                if (sortie == null)
                {
                    return NotFound(new { Message = $"Aucune sortie trouvée avec l'ID {sortieId}" });
                }

                var imageFields = new List<string?>
                {
                    sortie.ImageUrl,
                    sortie.Image1,
                    sortie.Image2,
                    sortie.Image3,
                    sortie.Image4,
                    sortie.Image5
                };

                var images = imageFields
                    .Where(img => !string.IsNullOrEmpty(img))
                    .Select(img => new 
                    {
                        Name = img,
                        Url = Url.Action("Get", "Images", new { imageName = img }, Request.Scheme)
                    })
                    .ToList();

                return Ok(images);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des images de la sortie");
                return StatusCode(500, new { Message = "Une erreur interne est survenue" });
            }
        }

        /// <summary>
        /// Sert le fichier image physique
        /// </summary>
        [HttpGet("{imageName}")]
        [ResponseCache(Duration = 86400)] // Cache pendant 24h
        public IActionResult Get(string imageName)
        {
            try
            {
                // Validation du nom de fichier
                if (string.IsNullOrWhiteSpace(imageName) || imageName.Contains(".."))
                {
                    return BadRequest(new { Message = "Nom de fichier invalide" });
                }

                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
                var imagePath = Path.Combine(uploadsPath, imageName);

                if (!System.IO.File.Exists(imagePath))
                {
                    _logger.LogWarning($"Fichier image non trouvé: {imageName}");
                    return NotFound(new { Message = "Image non trouvée" });
                }

                // Détection du type MIME
                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(imageName, out var contentType))
                {
                    contentType = "application/octet-stream";
                }

                return PhysicalFile(imagePath, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors du chargement de l'image {imageName}");
                return StatusCode(500, new { Message = "Erreur lors du chargement de l'image" });
            }
        }

        /// <summary>
        /// Supprime une image spécifique
        /// </summary>
        [Authorize]
        [HttpDelete("{imageName}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(string imageName)
        {
            try
            {
                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
                var imagePath = Path.Combine(uploadsPath, imageName);

                if (!System.IO.File.Exists(imagePath))
                {
                    return NotFound();
                }

                System.IO.File.Delete(imagePath);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression de l'image {imageName}");
                return StatusCode(500, new { Message = "Erreur lors de la suppression" });
            }
        }
    }
}