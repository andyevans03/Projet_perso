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

        [HttpGet("sortie/{sortieId}")]
        public IActionResult GetSortieImages(int sortieId)
        {
            var sortie = _context.Sorties
                .Where(s => s.Id == sortieId)
                .Select(s => new
                {
                    s.ImageUrl,
                    s.Image1,
                    s.Image2,
                    s.Image3,
                    s.Image4,
                    s.Image5
                })
                .FirstOrDefault();

            if (sortie == null)
                return NotFound();

            var imageNames = new List<string>();

            // Add non-empty images to the list
            if (!string.IsNullOrEmpty(sortie.ImageUrl)) imageNames.Add(sortie.ImageUrl);
            if (!string.IsNullOrEmpty(sortie.Image1)) imageNames.Add(sortie.Image1);
            if (!string.IsNullOrEmpty(sortie.Image2)) imageNames.Add(sortie.Image2);
            if (!string.IsNullOrEmpty(sortie.Image3)) imageNames.Add(sortie.Image3);
            if (!string.IsNullOrEmpty(sortie.Image4)) imageNames.Add(sortie.Image4);
            if (!string.IsNullOrEmpty(sortie.Image5)) imageNames.Add(sortie.Image5);

            return Ok(imageNames);
        }

    }
}