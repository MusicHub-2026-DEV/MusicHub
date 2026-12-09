namespace MusicHub.Services.Spotify;

public class SpotifyTokenResponse
{
    public string AccessToken { get; set; } = null!;

    public int ExpiresIn { get; set; }
}

public class SpotifySearchResponse
{
    public SpotifyTrackPage Tracks { get; set; } = null!;
}

public class SpotifyTrackPage
{
    public List<SpotifyTrack> Items { get; set; } = new();
}

public class SpotifyTrack
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int DurationMs { get; set; }
    public string Uri { get; set; } = null!;
    public List<SpotifyArtist> Artists { get; set; } = new();
    public SpotifyAlbum Album { get; set; } = null!;
}

public class SpotifyArtist
{
    public string Name { get; set; } = null!;
}

// Resposta de GET /v1/artists/{id}: tem mais campos que o SpotifyArtist usado dentro da faixa
public class SpotifyArtistDetail
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public List<string> Genres { get; set; } = new();
    public List<SpotifyImage> Images { get; set; } = new();
    public SpotifyFollowers? Followers { get; set; }
}

public class SpotifyFollowers
{
    public int Total { get; set; }
}

public class SpotifyAlbum
{
    public string Name { get; set; } = null!;
    public List<SpotifyImage> Images { get; set; } = new();
}

public class SpotifyImage
{
    public string Url { get; set; } = null!;
}