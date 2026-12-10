using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.Services.Spotify;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

/// <summary>
/// "Importar do Spotify" no painel admin (/Admin/Importar). É o ÚNICO lugar do site que gasta a cota do Spotify:
/// o admin busca uma música, escolhe o gênero e importa o álbum inteiro (artistas, capa e músicas) para o banco.
/// Depois disso o álbum aparece no site e pode ser editado como qualquer outro.
/// </summary>
[Authorize(Roles = "Administrador")]
[Route("Admin/Importar")]
public class ImportarAdminController : Controller
{
    private const string ViewImportar = "~/Views/Admin/Importar/Index.cshtml";

    private readonly AppDbContext _context;
    private readonly SpotifyService _spotify;

    public ImportarAdminController(AppDbContext context, SpotifyService spotify)
    {
        _context = context;
        _spotify = spotify;
    }

    // GET /Admin/Importar?q=  → cada busca custa 1 da cota
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q)
    {
        q = q?.Trim();

        var model = new ImportarViewModel
        {
            Busca = q,
            Generos = await _context.Genero.AsNoTracking().OrderBy(g => g.Nome).ToListAsync()
        };

        if (string.IsNullOrEmpty(q)) return View(ViewImportar, model);

        try
        {
            model.Resultados = await _spotify.SearchTracksAsync(q);
        }
        catch (HttpRequestException erro)
        {
            TempData["Erro"] = $"Não foi possível buscar no Spotify agora. {erro.Message}";
            return View(ViewImportar, model);
        }

        // para mostrar "Já importado" em vez do botão
        var albunsDoSpotify = model.Resultados.Select(m => m.IdAlbumNavigation.SpotifyId).ToList();
        model.JaImportados = await _context.Album
            .Where(a => albunsDoSpotify.Contains(a.SpotifyId))
            .Select(a => a.SpotifyId)
            .ToListAsync();

        return View(ViewImportar, model);
    }

    // POST /Admin/Importar → custa 1 (o álbum) + 1 por artista novo (a foto dele)
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Importar(string spotifyIdAlbum, int idGenero, string? q)
    {
        if (await _context.Album.AnyAsync(a => a.SpotifyId == spotifyIdAlbum))
        {
            TempData["Erro"] = "Esse álbum já foi importado.";
            return RedirectToAction(nameof(Index), new { q });
        }

        if (!await _context.Genero.AnyAsync(g => g.IdGenero == idGenero))
        {
            TempData["Erro"] = "Escolha um gênero válido.";
            return RedirectToAction(nameof(Index), new { q });
        }

        try
        {
            var album = await _spotify.GetAlbumAsync(spotifyIdAlbum);

            if (album == null)
            {
                TempData["Erro"] = "Álbum não encontrado no Spotify.";
                return RedirectToAction(nameof(Index), new { q });
            }

            album.IdGenero = idGenero;
            album.IdArtista = await ArtistasDoBancoAsync(album.IdArtista);

            // as colunas do banco têm tamanho máximo (VARCHAR 120) e alguns nomes do Spotify passam disso
            album.Nome = Cortar(album.Nome, 120);
            foreach (var musica in album.Musica)
                musica.Nome = Cortar(musica.Nome, 120);

            // a mesma música pode já estar no banco por outro álbum (ex.: single e depois o álbum): não repete
            var idsMusicas = album.Musica.Select(m => m.SpotifyId).ToList();
            var jaNoBanco = await _context.Musica.Where(m => idsMusicas.Contains(m.SpotifyId)).Select(m => m.SpotifyId).ToListAsync();
            album.Musica = album.Musica.Where(m => !jaNoBanco.Contains(m.SpotifyId)).ToList();

            _context.Album.Add(album);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"\"{album.Nome}\" importado com {album.Musica.Count} músicas.";
        }
        catch (HttpRequestException erro)
        {
            TempData["Erro"] = $"Não foi possível importar agora. {erro.Message}";
        }

        return RedirectToAction(nameof(Index), new { q });
    }

    // Troca os artistas que vieram do Spotify pelos do banco: quem já existe (mesmo SpotifyId) é reaproveitado,
    // quem não existe é criado com a foto (o álbum do Spotify não traz a foto do artista, por isso a chamada extra)
    private async Task<List<Artista>> ArtistasDoBancoAsync(ICollection<Artista> doSpotify)
    {
        var ids = doSpotify.Select(a => a.SpotifyId).ToList();
        var existentes = await _context.Artista.Where(a => ids.Contains(a.SpotifyId)).ToListAsync();

        var novos = doSpotify.Where(a => !existentes.Any(e => e.SpotifyId == a.SpotifyId)).ToList();

        if (novos.Count > 0)
        {
            var comFoto = await _spotify.GetArtistsAsync(novos.Select(a => a.SpotifyId!));

            foreach (var novo in novos)
            {
                novo.Nome = Cortar(novo.Nome, 100);
                novo.CaminhoFoto = comFoto.FirstOrDefault(a => a.SpotifyId == novo.SpotifyId)?.CaminhoFoto;
            }
        }

        return existentes.Concat(novos).ToList();
    }

    private static string Cortar(string texto, int tamanho) => texto.Length <= tamanho ? texto : texto[..tamanho];
}
