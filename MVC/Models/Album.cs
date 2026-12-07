using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public int? IdArtista { get; set; }

    public string? Urlspotify { get; set; }

    public string? Nome { get; set; }

    public virtual Artista? IdArtistaNavigation { get; set; }

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}
