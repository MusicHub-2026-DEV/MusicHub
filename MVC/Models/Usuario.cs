using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Email { get; set; } = null!;

    public string Nome { get; set; } = null!;

    public string Senha { get; set; } = null!;

    public DateTime? DataCadastro { get; set; }

    public string? CaminhoFoto { get; set; }

    public bool? Excluido { get; set; }

    public virtual Administrador? Administrador { get; set; }

    public virtual ICollection<Pasta> Pasta { get; set; } = new List<Pasta>();

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Album> IdAlbum { get; set; } = new List<Album>();

    public virtual ICollection<Artista> IdArtista { get; set; } = new List<Artista>();

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();

    public virtual ICollection<Playlist> IdPlaylist { get; set; } = new List<Playlist>();
}
