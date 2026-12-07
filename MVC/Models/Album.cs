using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public int IdArtista { get; set; }

    public int IdGenero { get; set; }

    public string Nome { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public DateOnly? DataLancamento { get; set; }

    public string? CaminhoCapa { get; set; }

    public string? SpotifyId { get; set; }

    public bool Lancado { get; set; }

    public DateTime DataCadastro { get; set; }

    public bool Excluido { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Genero IdGeneroNavigation { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}
