using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;

namespace MusicHub.Controllers;

// Minhas playlists e a tela de uma playlist. Só entra quem está logado ([Authorize] manda pro login).
// Criar e Editar são do Diogo: é só adicionar as actions aqui embaixo.
[Authorize]
public class PlaylistController : Controller
{
    private readonly AppDbContext _context;

    public PlaylistController(AppDbContext context)
    {
        _context = context;
    }

    // o id do usuário logado foi guardado no login (ClaimTypes.NameIdentifier, na LoginController)
    private int IdUsuarioLogado => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /Playlist → as playlists do usuário logado
    public async Task<IActionResult> Index()
    {
        var playlists = await _context.Playlist
            .AsNoTracking()
            .Include(p => p.PlaylistMusica.Where(pm => !pm.IdMusicaNavigation.Excluido))
            .ThenInclude(pm => pm.IdMusicaNavigation)
            .Where(p => p.IdUsuario == IdUsuarioLogado && !p.Excluido)
            .OrderByDescending(p => p.DataCriacao)
            .ToListAsync();

        return View(playlists);
    }

    // GET /Playlist/Detalhes/5 → o dono vê sempre; os outros só se a playlist for pública
    public async Task<IActionResult> Detalhes(int id)
    {
        var playlist = await _context.Playlist
            .AsNoTracking()
            .Include(p => p.IdUsuario1)
            .Include(p => p.PlaylistMusica.Where(pm => !pm.IdMusicaNavigation.Excluido))
            .ThenInclude(pm => pm.IdMusicaNavigation)
            .ThenInclude(m => m.IdAlbumNavigation)
            .ThenInclude(a => a.IdArtista)
            .FirstOrDefaultAsync(p => p.IdPlaylist == id && !p.Excluido && (p.Publico || p.IdUsuario == IdUsuarioLogado));

        if (playlist == null) return NotFound();

        return View(playlist);
    }

    // POST /Playlist/Excluir/5 → não apaga do banco, só marca como excluída (igual artista e usuário)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var playlist = await MinhaPlaylistAsync(id);

        if (playlist == null) return NotFound();

        playlist.Excluido = true;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // POST /Playlist/AdicionarMusica → vem do botão "+" da busca (aberta pelo "Adicionar músicas" da playlist)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica(int idPlaylist, int idMusica, string? q, int quantidade = 10)
    {
        var playlist = await MinhaPlaylistAsync(idPlaylist);

        if (playlist == null) return NotFound();

        var musicaExiste = await _context.Musica.AnyAsync(m => m.IdMusica == idMusica && !m.Excluido);
        var jaEstaNaPlaylist = await _context.PlaylistMusica.AnyAsync(pm => pm.IdPlaylist == idPlaylist && pm.IdMusica == idMusica);

        if (musicaExiste && !jaEstaNaPlaylist)
        {
            _context.PlaylistMusica.Add(new PlaylistMusica { IdPlaylist = idPlaylist, IdMusica = idMusica });
            await _context.SaveChangesAsync();
        }

        // volta pra mesma busca, pra dar pra adicionar várias seguidas
        return RedirectToAction("Index", "Busca", new { q, quantidade, playlist = idPlaylist });
    }

    // POST /Playlist/RemoverMusica
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverMusica(int idPlaylist, int idMusica)
    {
        if (await MinhaPlaylistAsync(idPlaylist) == null) return NotFound();

        var item = await _context.PlaylistMusica.FirstOrDefaultAsync(pm => pm.IdPlaylist == idPlaylist && pm.IdMusica == idMusica);

        if (item != null)
        {
            _context.PlaylistMusica.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Detalhes), new { id = idPlaylist });
    }

    // Só devolve a playlist se ela for do usuário logado: é isso que impede alguém de mexer
    // na playlist de outra pessoa trocando o id na URL ou no formulário
    private Task<Playlist?> MinhaPlaylistAsync(int id)
    {
        return _context.Playlist.FirstOrDefaultAsync(p => p.IdPlaylist == id && p.IdUsuario == IdUsuarioLogado && !p.Excluido);
    }
}
