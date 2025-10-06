using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Youtube_API.Context;
using Youtube_API.Models;

namespace YouTube_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public VideosController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Video>>> GetVideos()
        {
            return await _context.Videos.ToListAsync();
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Video>> PostVideo([FromForm] VideoDto videoDto)
        {
            var caminhoRelativoCapa = SalvarArquivo(videoDto.Imagem, "capas");
            var caminhoRelativoVideo = SalvarArquivo(videoDto.VideoArquivo, "arquivos");

            if (caminhoRelativoCapa == null || caminhoRelativoVideo == null)
            {
                return BadRequest("Falha ao salvar um ou mais arquivos. Verifique a configuração da pasta 'wwwroot/uploads'.");
            }

            var video = new Video
            {
                Titulo = videoDto.Titulo,
                Canal = videoDto.Canal,
                CaminhoCapa = caminhoRelativoCapa,
                CaminhoVideo = caminhoRelativoVideo,
                DuracaoSegundos = videoDto.DuracaoSegundos,
                DataUpload = DateTime.Now 
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVideos), new { id = video.Id }, video);
        }

        private string SalvarArquivo(IFormFile arquivo, string subpasta)
        {
            if (arquivo == null || arquivo.Length == 0)
            {
                return null;
            }

            try
            {
                var pastaUploads = Path.Combine(_hostEnvironment.WebRootPath, "uploads", subpasta);

                if (!Directory.Exists(pastaUploads))
                {
                    Directory.CreateDirectory(pastaUploads);
                }

                var nomeUnico = Guid.NewGuid().ToString() + Path.GetExtension(arquivo.FileName);
                var caminhoCompleto = Path.Combine(pastaUploads, nomeUnico);

                using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    arquivo.CopyTo(stream);
                }

                return $"/uploads/{subpasta}/{nomeUnico}";
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}