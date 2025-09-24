using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using spotifyy.Controllers.models;

namespace spotifyy.Context
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicaController : ControllerBase
    {
        private readonly SpotifyContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly string _storageRoot;

        public MusicaController(SpotifyContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
            _storageRoot = Path.Combine(_env.ContentRootPath, "Storage");
            Directory.CreateDirectory(_storageRoot);
        }

        [HttpPost("adicionar")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AdicionarMusica(
            [FromForm] string titulo,
            [FromForm] string artista,
            [FromForm] int duracao,
            [FromForm] IFormFile arquivoMp3,
            [FromForm] IFormFile capaImagem)
        {
            if (arquivoMp3 == null) return BadRequest("Envie o MP3.");

            var musicFolder = Path.Combine(_storageRoot, "musicas");
            var coverFolder = Path.Combine(_storageRoot, "capas");
            Directory.CreateDirectory(musicFolder);
            Directory.CreateDirectory(coverFolder);

            
            var mp3Ext = Path.GetExtension(arquivoMp3.FileName);
            var mp3FileName = $"{Guid.NewGuid()}{mp3Ext}";
            var mp3Path = Path.Combine(musicFolder, mp3FileName);
            using (var fs = new FileStream(mp3Path, FileMode.Create))
            {
                await arquivoMp3.CopyToAsync(fs);
            }

            string coverPath = null;
            if (capaImagem != null)
            {
                var coverExt = Path.GetExtension(capaImagem.FileName);
                var coverFileName = $"{Guid.NewGuid()}{coverExt}";
                coverPath = Path.Combine(coverFolder, coverFileName);
                using (var fs = new FileStream(coverPath, FileMode.Create))
                {
                    await capaImagem.CopyToAsync(fs);
                }
            }

            var musica = new Musica
            {
                Titulo = titulo,
                Artista = artista,

                ArquivoPath = mp3Path,
                CapaPath = coverPath
            };

            _db.Musicas.Add(musica);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(ObterMusica), new { id = musica.Id }, new { musica.Id });
        }




        [HttpGet("{id}")]
        public IActionResult ObterMusica(int id)
        {
            var m = _db.Musicas.Find(id);
            if (m == null) return NotFound();
            return Ok(m);
        }

   
        [HttpGet("{id}/arquivo")]
        public IActionResult GetArquivo(int id)
        {
            var musica = _db.Musicas.Find(id);
            if (musica == null || string.IsNullOrEmpty(musica.ArquivoPath)) return NotFound();

          
            return PhysicalFile(musica.ArquivoPath, "audio/mpeg", enableRangeProcessing: true);
        }

        [HttpGet("{id}/capa")]
        public IActionResult GetCapa(int id)
        {
            var musica = _db.Musicas.Find(id);
            if (musica == null || string.IsNullOrEmpty(musica.CapaPath)) return NotFound();

            var ext = Path.GetExtension(musica.CapaPath).ToLower();
            var contentType = ext == ".png" ? "image/png" : "image/jpeg";
            return PhysicalFile(musica.CapaPath, contentType);
        }
    }
}