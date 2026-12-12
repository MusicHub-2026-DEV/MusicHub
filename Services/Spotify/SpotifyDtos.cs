namespace MusicHub.Services.Spotify;

// Essas classes são só o "molde" do JSON que o Spotify devolve. Ninguém fora da SpotifyService usa elas:
// a service converte tudo para Artista, Album e Musica antes de entregar.

public class SpotifyTokenResponse
{
    public string AccessToken { get; set; } = null!;

    public int ExpiresIn { get; set; }
}

public class SpotifyPage<T>
{
    public List<T> Items { get; set; } = new();
    public string? Next { get; set; }
}

public class SpotifySearchResponse
{
    public SpotifyPage<SpotifyTrack>? Tracks { get; set; }
}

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

    public SpotifyAlbum? Album { get; set; }
}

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

    public string AlbumType { get; set; } = null!;

    public string? ReleaseDate { get; set; }

    public List<SpotifyImage> Images { get; set; } = new();
    public List<SpotifyArtist> Artists { get; set; } = new();

    public SpotifyPage<SpotifyTrack>? Tracks { get; set; }
}

public class SpotifyImage
{
    public string Url { get; set; } = null!;
}
