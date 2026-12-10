namespace MusicHub.Services.Spotify;

// Essas classes são só o "molde" do JSON que o Spotify devolve. Ninguém fora da SpotifyService usa elas:
// a service converte tudo para Artista, Album e Musica antes de entregar.

public class SpotifyTokenResponse
{
    public string AccessToken { get; set; } = null!;

    public int ExpiresIn { get; set; }
}

// Toda lista do Spotify vem embrulhada assim: { "items": [ ... ], "total": 100, ... }
public class SpotifyPage<T>
{
    public List<T> Items { get; set; } = new();
}

// GET /search: só vem preenchido o tipo que foi pedido (type=track, type=artist...)
public class SpotifySearchResponse
{
    public SpotifyPage<SpotifyTrack>? Tracks { get; set; }
}

// GET /artists?ids=...: vários artistas numa chamada só
public class SpotifyArtistsResponse
{
    public List<SpotifyArtist?> Artists { get; set; } = new();
}

public class SpotifyTrack
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int DurationMs { get; set; }
    public int TrackNumber { get; set; }
    public bool Explicit { get; set; }
    public string Uri { get; set; } = null!;
    public List<SpotifyArtist> Artists { get; set; } = new();

    // vem null quando a faixa já está dentro de um álbum (GET /albums/{id})
    public SpotifyAlbum? Album { get; set; }
}

// Dentro de uma faixa o artista vem sem foto; no GET /artists/{id} vem com Images
public class SpotifyArtist
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public List<SpotifyImage> Images { get; set; } = new();
}

public class SpotifyAlbum
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;

    // "album", "single" ou "compilation"
    public string AlbumType { get; set; } = null!;

    // pode vir "2020", "2020-03" ou "2020-03-20", depende do álbum
    public string? ReleaseDate { get; set; }

    public List<SpotifyImage> Images { get; set; } = new();
    public List<SpotifyArtist> Artists { get; set; } = new();

    // só vem no GET /albums/{id}
    public SpotifyPage<SpotifyTrack>? Tracks { get; set; }
}

public class SpotifyImage
{
    public string Url { get; set; } = null!;
}
