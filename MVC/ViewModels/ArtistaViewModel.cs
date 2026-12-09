using MusicHub.Models;

namespace MusicHub.ViewModels;

public class ArtistaViewModel
{
    public Artista Artist { get; set; } = null!;

    public int Followers { get; set; }

    // Foto final exibida na tela (banco ou Spotify, conforme a regra do controller)
    public string? Foto { get; set; }

    public List<Musica> TopTracks { get; set; } = new();

    public List<Album> Albums { get; set; } = new();
}
