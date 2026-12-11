using MusicHub.Models;

namespace MusicHub.ViewModels;

public class ImportarViewModel
{
    public string? Busca { get; set; }
    public List<Genero> Generos { get; set; } = new();

    // o que o Spotify devolveu (ainda não está no banco: IdMusica = 0)
    public List<Musica> Resultados { get; set; } = new();

    // SpotifyId dos álbuns que já estão no banco
    public List<string?> JaImportados { get; set; } = new();
}
