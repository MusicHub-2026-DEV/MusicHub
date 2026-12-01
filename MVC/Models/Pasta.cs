using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Pasta
{
    public int IdPasta { get; set; }

    public int? IdUsuario { get; set; }

    public string? NomePasta { get; set; }

    public DateTime? DataCriacao { get; set; }

    public bool? Excluido { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }

    public virtual ICollection<Playlist> IdPlaylist { get; set; } = new List<Playlist>();
}
