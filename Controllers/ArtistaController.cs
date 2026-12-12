using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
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

        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario))
        {
            model.Seguindo = await _context.Usuario
                .AnyAsync(u => u.IdUsuario == idUsuario && u.IdArtista.Any(a => a.IdArtista == id));
        }

        return View(model);
    }

    // POST /Artista/Seguir/5 → segue ou deixa de seguir; o JS recebe { seguindo, seguidores }, sem JS volta para o artista
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seguir(int id)
    {
        var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == id && !a.Excluido);
        if (artista == null) return NotFound();

        var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var usuario = await _context.Usuario
            .Include(u => u.IdArtista.Where(a => a.IdArtista == id))
            .FirstAsync(u => u.IdUsuario == idUsuario);

        var seguindo = !usuario.IdArtista.Any();
        if (seguindo) usuario.IdArtista.Add(artista);
        else usuario.IdArtista.Clear();

        await _context.SaveChangesAsync();

        if (Request.Headers.Accept.ToString().Contains("application/json"))
        {
            var seguidores = await _context.Artista.Where(a => a.IdArtista == id).Select(a => a.IdUsuario.Count).FirstAsync();
            return Json(new { seguindo, seguidores });
        }

        return RedirectToAction(nameof(Index), new { id });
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
