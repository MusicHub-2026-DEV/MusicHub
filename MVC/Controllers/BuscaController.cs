using Microsoft.AspNetCore.Mvc;
using MusicHub.Services.Spotify;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class BuscaController : Controller
{
    private readonly SpotifyService _spotify;

    public BuscaController(SpotifyService spotify)
    {
        _spotify = spotify;
    }

    public async Task<IActionResult> Index(string? q)
    {
        if (String.IsNullOrWhiteSpace(q))
            return View(new List<MusicaViewModel>());

        var musicas = await _spotify.SearchTracksAsync(q);
        return View(musicas);
    }
}