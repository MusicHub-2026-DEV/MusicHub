using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MusicHub.Models;

namespace MusicHub.Services.Spotify;

public class SpotifyService
{
    private static string? _token;
    private static DateTime _expiesIn;

    // Guarda até quando o Spotify nos bloqueou (429), para valer mesmo depois de reiniciar o site
    private static readonly string ArquivoBloqueio = Path.Combine("Temp", "spotify-bloqueio.txt");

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

        VerificarBloqueio();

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

        RegistrarBloqueioSe429(response);
        response.EnsureSuccessStatusCode();

        var token = await response.Content.ReadFromJsonAsync<SpotifyTokenResponse>(JsonOptions);

        _token = token!.AccessToken;
        _expiesIn = DateTime.UtcNow.AddSeconds(token.ExpiresIn - 60);

        return _token;
    }

    private async Task<T?> GetAsync<T>(string caminho)
    {
        VerificarBloqueio();

        var request = new HttpRequestMessage(HttpMethod.Get, $"https://api.spotify.com/v1/{caminho}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GetTokenAsync());

        var response = await _http.SendAsync(request);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return default;

        RegistrarBloqueioSe429(response);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>(JsonOptions);
    }

    private static void VerificarBloqueio()
    {
        if (!File.Exists(ArquivoBloqueio)) return;

        var bloqueadoAte = DateTime.Parse(File.ReadAllText(ArquivoBloqueio), null, System.Globalization.DateTimeStyles.RoundtripKind);

        if (DateTime.UtcNow < bloqueadoAte)
            throw new HttpRequestException($"O Spotify bloqueou o uso da API por excesso de requisições até {bloqueadoAte.ToLocalTime():dd/MM HH:mm}.",
                null, System.Net.HttpStatusCode.TooManyRequests);

        File.Delete(ArquivoBloqueio);
    }

    // Retry-After: quanto tempo o Spotify pede para esperar (em segundos ou como data)
    private static void RegistrarBloqueioSe429(HttpResponseMessage response)
    {
        if (response.StatusCode != System.Net.HttpStatusCode.TooManyRequests) return;

        var retry = response.Headers.RetryAfter;
        var bloqueadoAte = retry?.Date?.UtcDateTime ?? DateTime.UtcNow + (retry?.Delta ?? TimeSpan.FromSeconds(30));

        Directory.CreateDirectory("Temp");
        File.WriteAllText(ArquivoBloqueio, bloqueadoAte.ToString("o"));

        // lança já com a mensagem em português e o horário, em vez do erro genérico do EnsureSuccessStatusCode
        VerificarBloqueio();
    }

    // Custa 1 da cota por busca (10 resultados, o máximo que o Spotify deixa no nosso modo)
    public async Task<List<Musica>> SearchTracksAsync(string busca)
    {
        var resposta = await GetAsync<SpotifySearchResponse>($"search?type=track&limit=10&q={Uri.EscapeDataString(busca)}");

        return resposta?.Tracks?.Items.Select(t => ParaMusica(t)).ToList() ?? new();
    }

    // Só para pegar a foto dos artistas. Atenção: aqui o Spotify cobra 1 da cota POR ARTISTA, não por chamada
    public async Task<List<Artista>> GetArtistsAsync(IEnumerable<string> ids)
    {
        var artistas = new List<Artista>();

        foreach (var grupo in ids.Distinct().Chunk(20))
        {
            var resposta = await GetAsync<SpotifyArtistsResponse>($"artists?ids={string.Join(",", grupo)}");
            artistas.AddRange(resposta?.Artists.Where(a => a != null).Select(a => ParaArtista(a!)) ?? []);
        }

        return artistas;
    }

    // Custa 1 da cota. A música já vem com o álbum dela (nome, capa, data e artistas)
    public async Task<Musica?> GetTrackAsync(string spotifyId)
    {
        var resposta = await GetAsync<SpotifyTrack>($"tracks/{Uri.EscapeDataString(spotifyId)}");

        return resposta == null ? null : ParaMusica(resposta);
    }

    // Aceita o link (open.spotify.com/track/ID?si=...), a URI (spotify:track:ID) ou o ID puro.
    // tipo: "track", "album" ou "artist". Não chama o Spotify, então não gasta cota.
    public static string? ExtrairSpotifyId(string? texto, string tipo)
    {
        if (string.IsNullOrWhiteSpace(texto)) return null;

        // procura "track/ID" ou "track:ID"; o ID do Spotify tem sempre 22 letras e números
        var achou = System.Text.RegularExpressions.Regex.Match(texto, $@"{tipo}[/:]([A-Za-z0-9]{{22}})");
        if (achou.Success) return achou.Groups[1].Value;

        // não é link: aceita se já for o ID puro
        return System.Text.RegularExpressions.Regex.IsMatch(texto.Trim(), "^[A-Za-z0-9]{22}$") ? texto.Trim() : null;
    }

    // Custa 1 da cota e já vem com as músicas do álbum
    public async Task<Album?> GetAlbumAsync(string spotifyId)
    {
        var resposta = await GetAsync<SpotifyAlbum>($"albums/{Uri.EscapeDataString(spotifyId)}");

        return resposta == null ? null : ParaAlbum(resposta);
    }

    private static Artista ParaArtista(SpotifyArtist a) => new()
    {
        Nome = a.Name,
        SpotifyId = a.Id,
        CaminhoFoto = a.Images.FirstOrDefault()?.Url
    };

    private static Album ParaAlbum(SpotifyAlbum a)
    {
        var album = new Album
        {
            Nome = a.Name,
            SpotifyId = a.Id,
            CaminhoCapa = a.Images.FirstOrDefault()?.Url,
            DataLancamento = ParaData(a.ReleaseDate),
            Lancado = true,

            Tipo = a.AlbumType switch
            {
                "single" => "Single",
                _ => "Album"
            },

            IdArtista = a.Artists.Select(ParaArtista).ToList()
        };
        album.Musica = a.Tracks?.Items.Select(t => ParaMusica(t, album)).ToList() ?? new();

        return album;
    }

    private static Musica ParaMusica(SpotifyTrack t, Album? album = null) => new()
    {
        Nome = t.Name,
        SpotifyId = t.Id,
        NumeroFaixa = t.TrackNumber,
        Duracao = t.DurationMs / 1000,
        Explicito = t.Explicit,
        IdAlbumNavigation = album ?? (t.Album != null ? ParaAlbum(t.Album) : new Album { Nome = "" })
    };

    private static DateOnly? ParaData(string? data)
    {
        if (data == null) return null;

        var completa = data.Length switch
        {
            4 => data + "-01-01",
            7 => data + "-01",
            _ => data
        };

        return DateOnly.TryParse(completa, out var resultado) ? resultado : null;
    }
}
