using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? CaminhoFoto { get; set; }

    public bool Publico { get; set; }

    public DateTime DataCriacao { get; set; }

    public bool Excluido { get; set; }

    public virtual Usuario IdUsuario1 { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();

    public virtual ICollection<Usuario> IdUsuarioNavigation { get; set; } = new List<Usuario>();
}
