using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;

namespace MusicHub.Controllers;

public class ArtistaController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(int id)
    {
        var model = await context.Artista
            .AsNoTracking()
            .Where(a => a.IdArtista == id && !a.Excluido)
            .Select(a => new ArtistaViewModel { Artist = a, Followers = a.IdUsuario.Count })
            .FirstOrDefaultAsync();

        if (model == null)
        {
            return NotFound();
        }

        model.Albums = await context.Album
            .AsNoTracking()
            .Where(a => a.IdArtista == id && a.Lancado && !a.Excluido)
            .OrderByDescending(a => a.DataLancamento)
            .ToListAsync();

        var albumIds = model.Albums.Select(a => a.IdAlbum).ToList();

        model.TopTracks = await context.Musica
            .AsNoTracking()
            .Include(m => m.IdAlbumNavigation)
            .Where(m => !m.Excluido && albumIds.Contains(m.IdAlbum))
            .OrderByDescending(m => m.IdUsuario.Count)
            .ThenBy(m => m.NumeroFaixa)
            .Take(5)
            .ToListAsync();

        return View(model);
    }
}
