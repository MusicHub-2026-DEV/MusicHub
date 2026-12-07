using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public int? IdAlbum { get; set; }

    public string? Urlspotify { get; set; }

    public string? Nome { get; set; }

    public virtual Album? IdAlbumNavigation { get; set; }

    public virtual ICollection<Artista> IdArtista { get; set; } = new List<Artista>();

    public virtual ICollection<Playlist> IdPlaylist { get; set; } = new List<Playlist>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}
