using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Services;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// A tela de um álbum (Index) é do Diogo: ele usa _catalogo.ObterAlbumAsync(id), que já traz os artistas e as músicas
public class AlbumController : Controller
{
    private readonly AppDbContext _context;
    private readonly CatalogoService _catalogo;

    public AlbumController(AppDbContext context, CatalogoService catalogo)
    {
        _context = context;
        _catalogo = catalogo;
    }

    public async Task<IActionResult> Lista(int? genero)
    {
        var model = new AlbunsViewModel
        {
            Albuns = await _catalogo.ListarAlbunsAsync(genero),
            Generos = await _context.Genero.AsNoTracking().OrderBy(g => g.Nome).ToListAsync(),
            GeneroSelecionado = genero
        };

        return View(model);
    }
}
