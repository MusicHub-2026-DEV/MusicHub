using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Artista
{
    public int IdArtista { get; set; }

    public string Nome { get; set; } = null!;

    public string? Biografia { get; set; }

    public string? CaminhoFoto { get; set; }

    public string? SpotifyId { get; set; }

    public DateTime DataCadastro { get; set; }

    public bool Excluido { get; set; }

    public virtual ICollection<Album> IdAlbum { get; set; } = new List<Album>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}
