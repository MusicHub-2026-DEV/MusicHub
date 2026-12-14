using System.ComponentModel.DataAnnotations.Schema;

namespace MusicHub.Models;

// Fica fora do Album.cs de propósito: o scaffold (--force) sobrescreve o Album.cs,
// mas não toca neste arquivo. Lembre de dar Include(a => a.IdArtista) antes de usar.
public partial class Album
{
    // "Tyler, The Creator, Frank Ocean": todos os artistas do álbum, como o Spotify mostra
    [NotMapped]
    public string NomesArtistas => string.Join(", ", IdArtista.Select(a => a.Nome));

    // Usado para links: o card do álbum aponta para a página do primeiro artista
    [NotMapped]
    public Artista? PrimeiroArtista => IdArtista.OrderBy(a => a.IdArtista).FirstOrDefault();
}
