using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public int? IdUsuario { get; set; }

    public string? Nome { get; set; }

    public string? Descricao { get; set; }

    public DateTime? DataCriacao { get; set; }

    public string? CaminhoFoto { get; set; }

    public bool? Publico { get; set; }

    public bool? Excluido { get; set; }

    public virtual Usuario? IdUsuario1 { get; set; }

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();

    public virtual ICollection<Pasta> IdPasta { get; set; } = new List<Pasta>();

    public virtual ICollection<Usuario> IdUsuarioNavigation { get; set; } = new List<Usuario>();
}
