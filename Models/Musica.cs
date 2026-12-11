using System;
using System.Collections.Generic;

namespace MusicHub.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public int IdAlbum { get; set; }

    public string Nome { get; set; } = null!;

    public int NumeroFaixa { get; set; }

    public int Duracao { get; set; }

    public bool Explicito { get; set; }

    public string? SpotifyId { get; set; }

    public string? CaminhoAudio { get; set; }

    public DateTime DataCadastro { get; set; }

    public bool Excluido { get; set; }

    public virtual Album IdAlbumNavigation { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}
