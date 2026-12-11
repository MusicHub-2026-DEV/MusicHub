using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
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

    // GET /Album/Index/5 → tela do álbum. Aberta para todos; só o "Salvar" precisa de login
    public async Task<IActionResult> Index(int id)
    {
        var album = await _catalogo.ObterAlbumAsync(id);

        // álbum ainda não lançado não aparece no site (igual às listas do CatalogoService)
        if (album == null || !album.Lancado) return NotFound();

        var model = new AlbumViewModel
        {
            Album = album,
            MaisDoArtista = await _catalogo.MaisDoArtistaAsync(album, 6),
            Relacionados = await _catalogo.RelacionadosAsync(album, 6),
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            model.Salvo = await _context.Usuario
                .AnyAsync(u => u.IdUsuario == IdUsuarioLogado && u.IdAlbum.Any(a => a.IdAlbum == id));
        }

        return View(model);
    }

    // POST /Album/Favoritar/5 → salva ou tira o álbum da biblioteca (tabela FavoritoAlbum).
    // O JS da tela chama por fetch e recebe { salvo }; sem JS o formulário volta para a tela do álbum.
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Favoritar(int id)
    {
        var album = await _context.Album.FirstOrDefaultAsync(a => a.IdAlbum == id && a.Lancado && !a.Excluido);
        if (album == null) return NotFound();

        // traz só este álbum na coleção de favoritos do usuário, para não carregar a biblioteca inteira
        var usuario = await _context.Usuario
            .Include(u => u.IdAlbum.Where(a => a.IdAlbum == id))
            .FirstAsync(u => u.IdUsuario == IdUsuarioLogado);

        var salvo = !usuario.IdAlbum.Any();
        if (salvo) usuario.IdAlbum.Add(album);
        else usuario.IdAlbum.Clear();

        await _context.SaveChangesAsync();

        if (Request.Headers.Accept.ToString().Contains("application/json"))
        {
            return Json(new { salvo });
        }

        return RedirectToAction(nameof(Index), new { id });
    }

    // o id do usuário logado foi guardado no login (ClaimTypes.NameIdentifier, na LoginController)
    private int IdUsuarioLogado => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
