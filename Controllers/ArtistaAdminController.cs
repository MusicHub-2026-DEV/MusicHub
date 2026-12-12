using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;
using MusicHub.Services.Spotify;

namespace MusicHub.Controllers;

[Authorize(Roles = "Administrador")]
[Route("Admin/Artista")]
public class ArtistaAdminController : Controller
{
    private const int ArtistasPorPagina = 12;
    private const string ViewLista = "~/Views/Admin/Artista/Index.cshtml";
    private const string ViewFormulario = "~/Views/Admin/Artista/Formulario.cshtml";

    private static readonly string[] ExtensoesFoto = [".jpg", ".jpeg", ".png", ".webp"];
    private const long TamanhoMaximoFoto = 5 * 1024 * 1024;

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ArtistaAdminController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? status, int? genero, string? ordem, int pagina = 1)
    {
        q = q?.Trim();
        status = status is "ativo" or "inativo" ? status : null;
        ordem = ordem is "nome" or "musicas" ? ordem : "recentes";

        var artistas = _context.Artista.AsNoTracking();

        var model = new ArtistaAdminViewModel
        {
            Busca = q,
            Status = status,
            Genero = genero,
            Ordem = ordem,
            TotalTodos = await artistas.CountAsync(),
            TotalAtivos = await artistas.CountAsync(a => !a.Excluido),
            Generos = await _context.Genero.AsNoTracking().OrderBy(g => g.Nome).ToListAsync(),
        };

        if (!string.IsNullOrEmpty(q))
        {
            artistas = artistas.Where(a => a.Nome.Contains(q));
        }

        if (status == "ativo")
        {
            artistas = artistas.Where(a => !a.Excluido);
        }
        else if (status == "inativo")
        {
            artistas = artistas.Where(a => a.Excluido);
        }

        if (genero.HasValue)
        {
            artistas = artistas.Where(a => a.IdAlbum.Any(al => al.IdGenero == genero && !al.Excluido));
        }

        artistas = ordem switch
        {
            "nome" => artistas.OrderBy(a => a.Nome).ThenBy(a => a.IdArtista),
            "musicas" => artistas
                .OrderByDescending(a => a.IdAlbum.Where(al => !al.Excluido).SelectMany(al => al.Musica).Count(m => !m.Excluido))
                .ThenBy(a => a.Nome),
            _ => artistas.OrderByDescending(a => a.DataCadastro).ThenByDescending(a => a.IdArtista),
        };

        model.TotalFiltrado = await artistas.CountAsync();
        model.TotalPaginas = Math.Max(1, (int)Math.Ceiling(model.TotalFiltrado / (double)ArtistasPorPagina));
        model.Pagina = Math.Clamp(pagina, 1, model.TotalPaginas);
        model.PrimeiroItem = model.TotalFiltrado == 0 ? 0 : (model.Pagina - 1) * ArtistasPorPagina + 1;
        model.UltimoItem = Math.Min(model.Pagina * ArtistasPorPagina, model.TotalFiltrado);

        model.Itens = await artistas
            .Skip((model.Pagina - 1) * ArtistasPorPagina)
            .Take(ArtistasPorPagina)
            .Select(a => new ArtistaAdminItem
            {
                IdArtista = a.IdArtista,
                Nome = a.Nome,
                CaminhoFoto = a.CaminhoFoto,
                Excluido = a.Excluido,
                TotalAlbuns = a.IdAlbum.Count(al => !al.Excluido),
                TotalMusicas = a.IdAlbum.Where(al => !al.Excluido).SelectMany(al => al.Musica).Count(m => !m.Excluido),
            })
            .ToListAsync();

        return View(ViewLista, model);
    }

    [HttpGet("Adicionar")]
    public IActionResult Adicionar()
    {
        return View(ViewFormulario, new ArtistaFormViewModel());
    }

    [HttpPost("Adicionar")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(TamanhoMaximoFoto + 1024 * 1024)]
    public async Task<IActionResult> Adicionar(ArtistaFormViewModel model)
    {
        Normalizar(model);

        var spotifyId = await ValidarAsync(model, idAtual: 0);

        if (!ModelState.IsValid)
        {
            return View(ViewFormulario, model);
        }

        var artista = new Artista
        {
            Nome = model.Nome,
            Biografia = model.Biografia,
            SpotifyId = spotifyId,
            Excluido = model.Status == "inativo",
        };

        if (model.Foto != null)
        {
            artista.CaminhoFoto = await SalvarFotoAsync(model.Foto);
        }
        else if (model.CaminhoFoto?.StartsWith("https://i.scdn.co/") == true)
        {
            // foto que veio do "Preencher com o Spotify" (só aceita o CDN do Spotify)
            artista.CaminhoFoto = model.CaminhoFoto;
        }

        _context.Artista.Add(artista);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Artista {artista.Nome} cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Editar/{id:int}")]
    public async Task<IActionResult> Editar(int id)
    {
        var artista = await _context.Artista.AsNoTracking().FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            TempData["Erro"] = "Artista não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        return View(ViewFormulario, new ArtistaFormViewModel
        {
            IdArtista = artista.IdArtista,
            Nome = artista.Nome,
            Biografia = artista.Biografia,
            LinkSpotify = artista.SpotifyId != null ? "https://open.spotify.com/artist/" + artista.SpotifyId : null,
            CaminhoFoto = artista.CaminhoFoto,
            Status = artista.Excluido ? "inativo" : "ativo",
        });
    }

    [HttpPost("Editar/{id:int}")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(TamanhoMaximoFoto + 1024 * 1024)]
    public async Task<IActionResult> Editar(int id, ArtistaFormViewModel model)
    {
        var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            TempData["Erro"] = "Artista não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        model.IdArtista = id;
        // guarda a foto que veio do "Preencher com o Spotify" antes de trocar pela atual (usada se a tela voltar com erro)
        var fotoDoSpotify = model.CaminhoFoto;
        model.CaminhoFoto = artista.CaminhoFoto;
        Normalizar(model);

        var spotifyId = await ValidarAsync(model, idAtual: id);

        if (model.Status == "inativo" && await TemAlbumAtivoAsync(id))
        {
            ModelState.AddModelError(nameof(model.Status), "O artista tem álbuns ativos. Exclua os álbuns antes de inativar.");
        }

        if (!ModelState.IsValid)
        {
            return View(ViewFormulario, model);
        }

        artista.Nome = model.Nome;
        artista.Biografia = model.Biografia;
        artista.SpotifyId = spotifyId;
        artista.Excluido = model.Status == "inativo";

        if (model.Foto != null)
        {
            artista.CaminhoFoto = await SalvarFotoAsync(model.Foto);
        }
        else if (fotoDoSpotify?.StartsWith("https://i.scdn.co/") == true)
        {
            artista.CaminhoFoto = fotoDoSpotify;
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Artista {artista.Nome} atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Excluir/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var artista = await _context.Artista.FindAsync(id);

        if (artista == null)
        {
            TempData["Erro"] = "Artista não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        if (await TemAlbumAtivoAsync(id))
        {
            TempData["Erro"] = $"{artista.Nome} tem álbuns ativos. Exclua os álbuns antes de excluir o artista.";
            return RedirectToAction(nameof(Index));
        }

        artista.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Artista {artista.Nome} excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    private static void Normalizar(ArtistaFormViewModel model)
    {
        model.Nome = model.Nome?.Trim() ?? string.Empty;
        model.Biografia = string.IsNullOrWhiteSpace(model.Biografia) ? null : model.Biografia.Trim();
        model.LinkSpotify = string.IsNullOrWhiteSpace(model.LinkSpotify) ? null : model.LinkSpotify.Trim();
    }

    private Task<bool> TemAlbumAtivoAsync(int idArtista) =>
        _context.Album.AnyAsync(al => !al.Excluido && al.IdArtista.Any(a => a.IdArtista == idArtista));

    private async Task<string?> ValidarAsync(ArtistaFormViewModel model, int idAtual)
    {
        string? spotifyId = null;

        if (await _context.Artista.AnyAsync(a => a.Nome == model.Nome && a.IdArtista != idAtual))
        {
            ModelState.AddModelError(nameof(model.Nome), "Já existe um artista com esse nome (confira também a aba Inativos).");
        }

        if (model.LinkSpotify != null)
        {
            spotifyId = SpotifyService.ExtrairSpotifyId(model.LinkSpotify, "artist");

            if (spotifyId == null)
            {
                ModelState.AddModelError(nameof(model.LinkSpotify), "Cole um link de artista do Spotify ou o ID (22 caracteres).");
            }
            else if (await _context.Artista.AnyAsync(a => a.SpotifyId == spotifyId && a.IdArtista != idAtual))
            {
                ModelState.AddModelError(nameof(model.LinkSpotify), "Já existe um artista com este Spotify.");
            }
        }

        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLowerInvariant();

            if (!ExtensoesFoto.Contains(extensao))
            {
                ModelState.AddModelError(nameof(model.Foto), "Formato de imagem inválido. Envie JPG, PNG ou WEBP.");
            }
            else if (model.Foto.Length > TamanhoMaximoFoto)
            {
                ModelState.AddModelError(nameof(model.Foto), "A foto deve ter no máximo 5 MB.");
            }
        }

        return spotifyId;
    }

    // Salva a foto em wwwroot/images/artista com nome único e devolve o caminho para o banco
    private async Task<string> SalvarFotoAsync(IFormFile foto)
    {
        var pasta = Path.Combine(_environment.WebRootPath, "images", "artista");
        Directory.CreateDirectory(pasta);

        var nomeArquivo = Guid.NewGuid() + Path.GetExtension(foto.FileName).ToLowerInvariant();

        using (var stream = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
        {
            await foto.CopyToAsync(stream);
        }

        return "/images/artista/" + nomeArquivo;
    }
}