using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Services;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class ArtistaController : Controller
{
    private readonly AppDbContext _context;
    private readonly CatalogoService _catalogo;

    public ArtistaController(AppDbContext context, CatalogoService catalogo)
    {
        _context = context;
        _catalogo = catalogo;
    }

    public async Task<IActionResult> Index(int id)
    {
        var model = await _catalogo.ObterArtistaAsync(id);

        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    public async Task<IActionResult> Lista(int? genero)
    {
        var model = new ArtistasViewModel
        {
            Artistas = await _catalogo.ListarArtistasAsync(genero),
            Generos = await _context.Genero.AsNoTracking().OrderBy(g => g.Nome).ToListAsync(),
            GeneroSelecionado = genero
        };

        return View(model);
    }
}
