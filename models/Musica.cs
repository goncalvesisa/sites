using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace spotifyy.Controllers.models
{
    public class Musica
    {
       public int Id { get; set; }
    public string Titulo { get; set; }
    public string Artista { get; set; }
    public string ArquivoPath { get; set; } // caminho físico no servidor
    public string CapaPath { get; set; } // caminho da imagem
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}