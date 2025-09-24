using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using spotifyy.Controllers.models;

namespace spotifyy.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class SpotifyController : ControllerBase
    {
        
        private static List<Musica> musicas = new List<Musica>
        {
            new Musica { Id = 1, Titulo = "Yellow", Artista = "Coldplay" },
            new Musica { Id = 2, Titulo = "God's Plan", Artista = "Drake" },
            new Musica { Id = 3, Titulo = "Envolver", Artista = "Anitta" }
        };

        
        [HttpGet("musicas")]
        public IActionResult GetMusicas()
        {
            return Ok(musicas);
        }

       
        [HttpPost("musicas")]
        public IActionResult AddMusica([FromBody] Musica novaMusica)
        {
            novaMusica.Id = musicas.Count + 1; 
            musicas.Add(novaMusica);
            return CreatedAtAction(nameof(GetMusicas), new { id = novaMusica.Id }, novaMusica);

        }
    }
}