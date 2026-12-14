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
        catch (Exception erro) when (FalhaDoSpotify(erro))
        {
            TempData["Erro"] = MensagemDeErro(erro);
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

    // GET /Admin/Importar/Album/{spotifyId} → as músicas do álbum, todas marcadas, para o admin escolher. Custa 1 da cota por página de faixas
    [HttpGet("Album/{spotifyId}")]
    public async Task<IActionResult> Album(string spotifyId, string? q)
    {
        if (await _context.Album.AnyAsync(a => a.SpotifyId == spotifyId))
        {
            TempData["Erro"] = "Esse álbum já foi importado.";
            return RedirectToAction(nameof(Index), new { q });
        }

        try
        {
            var album = await _spotify.GetAlbumAsync(spotifyId);

            if (album == null)
            {
                TempData["Erro"] = "Álbum não encontrado no Spotify.";
                return RedirectToAction(nameof(Index), new { q });
            }

            var idsMusicas = album.Musica.Select(m => m.SpotifyId).ToList();

            return View("~/Views/Admin/Importar/Album.cshtml", new ImportarAlbumViewModel
            {
                Album = album,
                Busca = q,
                Generos = await _context.Genero.AsNoTracking().OrderBy(g => g.Nome).ToListAsync(),
                JaNoBanco = await _context.Musica.Where(m => idsMusicas.Contains(m.SpotifyId)).Select(m => m.SpotifyId).ToListAsync()
            });
        }
        catch (Exception erro) when (FalhaDoSpotify(erro))
        {
            TempData["Erro"] = MensagemDeErro(erro);
            return RedirectToAction(nameof(Index), new { q });
        }
    }

    // POST /Admin/Importar → importa só as músicas marcadas (faixas). Busca o álbum de novo no Spotify, porque o que vem do
    // formulário não é confiável. Custa 1 por página de faixas + 1 por artista novo (a foto dele)
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Importar(string spotifyIdAlbum, int idGenero, List<string> faixas, string? q)
    {
        if (faixas.Count == 0)
        {
            TempData["Erro"] = "Marque pelo menos uma música para importar.";
            return RedirectToAction(nameof(Index), new { q });
        }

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
            album.Musica = album.Musica.Where(m => faixas.Contains(m.SpotifyId!) && !jaNoBanco.Contains(m.SpotifyId)).ToList();

            _context.Album.Add(album);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"\"{album.Nome}\" importado com {album.Musica.Count} músicas.";
        }
        catch (Exception erro) when (FalhaDoSpotify(erro))
        {
            TempData["Erro"] = MensagemDeErro(erro);
        }

        return RedirectToAction(nameof(Index), new { q });
    }

    // GET /Admin/Importar/Preencher?link=...&tipo=track|album → custa 1 da cota por clique
    // Usado pelo botão "Preencher com o Spotify" dos formulários de música e de álbum (preencher_spotify.js).
    // Não grava nada: só devolve os dados em JSON para o formulário. Quem salva é o MusicaController / AlbumAdminController.
    [HttpGet("Preencher")]
    public async Task<IActionResult> Preencher(string? link, string tipo)
    {
        if (tipo != "track" && tipo != "album" && tipo != "artist")
            return BadRequest(new { erro = "Tipo inválido." });

        var spotifyId = SpotifyService.ExtrairSpotifyId(link, tipo);

        if (spotifyId == null)
            return BadRequest(new { erro = tipo switch { "track" => "Cole um link de música do Spotify.", "album" => "Cole um link de álbum do Spotify.", _ => "Cole um link de artista do Spotify." } });

        try
        {
            return tipo switch
            {
                "track" => await PreencherMusicaAsync(spotifyId),
                "album" => await PreencherAlbumAsync(spotifyId),
                _ => await PreencherArtistaAsync(spotifyId)
            };
        }
        catch (Exception erro) when (FalhaDoSpotify(erro))
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { erro = MensagemDeErro(erro) });
        }
    }

    private async Task<IActionResult> PreencherMusicaAsync(string spotifyId)
    {
        var musica = await _spotify.GetTrackAsync(spotifyId);

        if (musica == null)
            return NotFound(new { erro = "Música não encontrada no Spotify." });

        var album = musica.IdAlbumNavigation;

        // o álbum da música já está no banco? (pelo SpotifyId) então o formulário já seleciona ele
        var albumDoBanco = await _context.Album
            .Where(a => a.SpotifyId == album.SpotifyId)
            .Select(a => new { a.IdAlbum, a.Excluido })
            .FirstOrDefaultAsync();

        // para o formulário avisar "essa música já está cadastrada" (no Editar ele ignora a própria música)
        var idJaCadastrada = await _context.Musica
            .Where(m => m.SpotifyId == spotifyId)
            .Select(m => (int?)m.IdMusica)
            .FirstOrDefaultAsync();

        return Json(new
        {
            spotifyId,
            nome = Cortar(musica.Nome, 120),
            duracao = $"{musica.Duracao / 60}:{musica.Duracao % 60:00}",
            numeroFaixa = musica.NumeroFaixa,
            explicito = musica.Explicito,
            idJaCadastrada,
            album = new
            {
                nome = album.Nome,
                artistas = album.NomesArtistas,
                idAlbum = albumDoBanco is { Excluido: false } ? albumDoBanco.IdAlbum : (int?)null
            }
        });
    }

    private async Task<IActionResult> PreencherArtistaAsync(string spotifyId)
    {
        var artista = (await _spotify.GetArtistsAsync([spotifyId])).FirstOrDefault();

        if (artista == null)
            return NotFound(new { erro = "Artista não encontrado no Spotify." });

        var idJaCadastrado = await _context.Artista
            .Where(a => a.SpotifyId == spotifyId)
            .Select(a => (int?)a.IdArtista)
            .FirstOrDefaultAsync();

        return Json(new { spotifyId, nome = Cortar(artista.Nome, 100), foto = artista.CaminhoFoto, idJaCadastrado });
    }

    private async Task<IActionResult> PreencherAlbumAsync(string spotifyId)
    {
        var album = await _spotify.GetAlbumAsync(spotifyId);

        if (album == null)
            return NotFound(new { erro = "Álbum não encontrado no Spotify." });

        var idsSpotify = album.IdArtista.Select(a => a.SpotifyId).ToList();
        var artistasDoBanco = await _context.Artista
            .Where(a => idsSpotify.Contains(a.SpotifyId) && !a.Excluido)
            .Select(a => new { a.IdArtista, a.SpotifyId })
            .ToListAsync();

        var idJaCadastrado = await _context.Album
            .Where(a => a.SpotifyId == spotifyId)
            .Select(a => (int?)a.IdAlbum)
            .FirstOrDefaultAsync();

        return Json(new
        {
            spotifyId,
            nome = Cortar(album.Nome, 120),
            tipo = album.Tipo,
            dataLancamento = album.DataLancamento?.ToString("yyyy-MM-dd"),
            capa = album.CaminhoCapa,
            faixas = album.Musica.Count,
            idJaCadastrado,
            artistas = album.IdArtista.Select(a => new
            {
                nome = a.Nome,
                idArtista = artistasDoBanco.FirstOrDefault(b => b.SpotifyId == a.SpotifyId)?.IdArtista
            })
        });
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

    // Spotify fora do ar, recusando (HttpRequestException) ou demorando demais (TaskCanceledException, o timeout do HttpClient)
    private static bool FalhaDoSpotify(Exception erro) => erro is HttpRequestException or TaskCanceledException;

    // O bloqueio por excesso de uso (429) já vem em português com o horário (SpotifyService); o resto vira uma mensagem fixa
    private static string MensagemDeErro(Exception erro) =>
        erro is HttpRequestException { StatusCode: System.Net.HttpStatusCode.TooManyRequests }
            ? erro.Message
            : "Não foi possível falar com o Spotify agora. Tente de novo em alguns minutos.";

    private static string Cortar(string texto, int tamanho) => texto.Length <= tamanho ? texto : texto[..tamanho];
}
