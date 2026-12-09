using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var albums = _context.Album
            .AsNoTracking()
            .Include(a => a.IdArtistaNavigation)
            .Where(a => a.Lancado && !a.Excluido);

        var model = new HomeViewModel
        {
            TopTracks = await _context.Musica
                .AsNoTracking()
                .Include(m => m.IdAlbumNavigation)
                .ThenInclude(a => a.IdArtistaNavigation)
                .Where(m => !m.Excluido && m.IdAlbumNavigation.Lancado && !m.IdAlbumNavigation.Excluido)
                .OrderByDescending(m => m.IdUsuario.Count)
                .Take(10)
                .ToListAsync(),

            Trending = await albums.OrderByDescending(a => a.IdUsuario.Count).Take(4).ToListAsync(),

            Releases = await albums.OrderByDescending(a => a.DataLancamento).Take(4).ToListAsync()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
