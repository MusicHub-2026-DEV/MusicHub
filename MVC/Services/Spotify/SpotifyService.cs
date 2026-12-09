using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MusicHub.ViewModels;

namespace MusicHub.Services.Spotify;

public class SpotifyService
{
    private static string? _token;
    private static DateTime _expiesIn;

    // Isso converte a API pra que por exemplo: um campo do json que viria como acess_token vira AcessToken igual do SpotifyDtos
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public SpotifyService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<string> GetTokenAsync()
    {
        if (_token != null && DateTime.UtcNow < _expiesIn) return _token;

        string clientId = _config["SPOTIFY_CLIENT_ID"]!;
        string clientSecret = _config["SPOTIFY_CLIENT_SECRET"]!;

        string idSecret = $"{clientId}:{clientSecret}";
        string credencials = Convert.ToBase64String(Encoding.UTF8.GetBytes(idSecret));

        var request = new HttpRequestMessage(HttpMethod.Post, "https://accounts.spotify.com/api/token");

        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credencials);

        request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials"
        });

        var response = await _http.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<SpotifyTokenResponse>(JsonOptions);

        _token = token!.AccessToken;
        _expiesIn = DateTime.UtcNow.AddSeconds(token.ExpiresIn - 60);

        return _token;
    }

    // Retorna null se o artista não existir no Spotify (ex.: SpotifyId errado no cadastro)
    public async Task<SpotifyArtistDetail?> GetArtistAsync(string spotifyId)
    {
        var token = await GetTokenAsync();
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/artists/{Uri.EscapeDataString(spotifyId)}");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.SendAsync(request);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<SpotifyArtistDetail>(JsonOptions);
    }

    public async Task<List<MusicaViewModel>> SearchTracksAsync(string query)
    {
        var token = await GetTokenAsync();
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/search?type=track&limit=10&q={Uri.EscapeDataString(query)}");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _http.SendAsync(request);

        response.EnsureSuccessStatusCode();

        var searchResponse = await response.Content.ReadFromJsonAsync<SpotifySearchResponse>(JsonOptions);

        return searchResponse!.Tracks.Items.Select(t => new MusicaViewModel
        {
            Name = t.Name,
            Artist = string.Join(", ", t.Artists.Select(a => a.Name)),
            Cover = t.Album.Images.FirstOrDefault()?.Url,
            DurationMs = t.DurationMs,
            SpotifyUri = t.Uri
        }).ToList();
    }
}