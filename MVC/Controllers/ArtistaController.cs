using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.Services.Spotify;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class ArtistaController : Controller
{
    private readonly AppDbContext _context;
    private readonly SpotifyService _spotify;

    public ArtistaController(AppDbContext context, SpotifyService spotify)
    {
        _context = context;
        _spotify = spotify;
    }

    public async Task<IActionResult> Index(int id)
    {
        var model = await _context.Artista
            .AsNoTracking()
            .Where(a => a.IdArtista == id && !a.Excluido)
            .Select(a => new ArtistaViewModel { Artist = a, Followers = a.IdUsuario.Count })
            .FirstOrDefaultAsync();

        if (model == null)
        {
            return NotFound();
        }

        model.Albums = await _context.Album
            .AsNoTracking()
            .Where(a => a.IdArtista.Any(ar => ar.IdArtista == id) && a.Lancado && !a.Excluido)
            .OrderByDescending(a => a.DataLancamento)
            .ToListAsync();

        var albumIds = model.Albums.Select(a => a.IdAlbum).ToList();

        model.TopTracks = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdAlbumNavigation)
            .Where(m => !m.Excluido && albumIds.Contains(m.IdAlbum))
            .OrderByDescending(m => m.IdUsuario.Count)
            .ThenBy(m => m.NumeroFaixa)
            .Take(5)
            .ToListAsync();

        model.Foto = model.Artist.CaminhoFoto;

        if (model.Artist.SpotifyId != null)
        {
            SpotifyArtistDetail? doSpotify = null;

            try
            {
                doSpotify = await _spotify.GetArtistAsync(model.Artist.SpotifyId);
            }
            catch (HttpRequestException)
            {
                // Spotify fora do ar ou limite de requisições: a página segue só com o banco
            }

            model.Foto ??= doSpotify?.Images.FirstOrDefault()?.Url;

            return View(model);
        }

        return View(model);
    }

    public async Task<IActionResult> Lista(int? genero)
    {
        var artistas = _context.Artista.AsNoTracking().Where(a => !a.Excluido);

        if (genero != null)
            artistas = artistas.Where(a => a.IdAlbum.Any(ab => ab.IdGenero == genero && !ab.Excluido));

        var model = new ArtistasViewModel
        {
            Artistas = await artistas.OrderBy(a => a.Nome).ToListAsync(),
            Generos = await _context.Genero.AsNoTracking().OrderBy(g => g.Nome).ToListAsync(),
            GeneroSelecionado = genero
        };

        return View(model);
    }
}
