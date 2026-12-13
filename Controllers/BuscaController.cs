using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.Services;

namespace MusicHub.Controllers;

public class BuscaController : Controller
{
    private readonly AppDbContext _context;
    private readonly CatalogoService _catalogo;

    public BuscaController(AppDbContext context, CatalogoService catalogo)
    {
        _context = context;
        _catalogo = catalogo;
    }

    // quantidade vem do botão "Mostrar mais" (?quantidade=20, 30...). Limitada a 100 pra ninguém pedir 10 mil pela URL
    // playlist vem do botão "Adicionar músicas" da tela da playlist: com ele, cada resultado ganha um "+"
    public async Task<IActionResult> Index(string? q, int quantidade = 10, int? playlist = null)
    {
        quantidade = Math.Clamp(quantidade, 10, 100);
        ViewData["Quantidade"] = quantidade;

        // só vale se a playlist for do usuário logado (senão a busca abre normal, sem o "+")
        if (playlist != null && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario))
        {
            ViewData["Playlist"] = await _context.Playlist
                .AsNoTracking()
                .Include(p => p.PlaylistMusica)
                .FirstOrDefaultAsync(p => p.IdPlaylist == playlist && p.IdUsuario == idUsuario && !p.Excluido);
        }

        if (String.IsNullOrWhiteSpace(q))
            return View(new List<Musica>());

        q = q.Trim();

        // Artistas e Álbuns (até 6 de cada, só do banco). No modo "adicionar à playlist" só as músicas interessam
        if (ViewData["Playlist"] == null)
        {
            ViewData["Artistas"] = await _catalogo.BuscarArtistasAsync(q, 6);
            ViewData["Albuns"] = await _catalogo.BuscarAlbunsAsync(q, 6);
        }

        var musicas = await _catalogo.BuscarMusicasAsync(q, quantidade);
        return View(musicas);
    }
}
