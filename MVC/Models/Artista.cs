using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Artista
{
    public int IdArtista { get; set; }

    public string? Urlspotify { get; set; }

    public string? Nome { get; set; }

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}
