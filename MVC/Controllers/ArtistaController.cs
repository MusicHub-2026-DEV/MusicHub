using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class ArtistaController : Controller
{
    private readonly AppDbContext _context;

    public ArtistaController(AppDbContext context)
    {
        _context = context;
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
            .Where(a => a.IdArtista == id && a.Lancado && !a.Excluido)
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

        return View(model);
    }
}
