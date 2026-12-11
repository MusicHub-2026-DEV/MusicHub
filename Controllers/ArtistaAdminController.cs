using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

/// <summary>
/// CRUD de artistas do painel admin (/Admin/Artista).
/// A página pública do artista continua no ArtistaController (/Artista/Index/{id}).
/// </summary>
[Authorize(Roles = "Administrador")]
[Route("Admin/Artista")]
public class ArtistaAdminController : Controller
{
    private const int ArtistasPorPagina = 12;
    private const string ViewLista = "~/Views/Admin/Artista/Index.cshtml";
    private const string ViewFormulario = "~/Views/Admin/Artista/Formulario.cshtml";

    private static readonly string[] ExtensoesFoto = [".jpg", ".jpeg", ".png", ".webp"];
    private const long TamanhoMaximoFoto = 5 * 1024 * 1024; // 5 MB

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ArtistaAdminController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // GET /Admin/Artista?q=&status=&genero=&ordem=&pagina=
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
            // Contagens das abas (Ativo = não excluído, Inativo = excluído)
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

    // GET /Admin/Artista/Adicionar
    [HttpGet("Adicionar")]
    public IActionResult Adicionar()
    {
        return View(ViewFormulario, new ArtistaFormViewModel());
    }

    // POST /Admin/Artista/Adicionar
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

        _context.Artista.Add(artista);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Artista {artista.Nome} cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Admin/Artista/Editar/5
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

    // POST /Admin/Artista/Editar/5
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

        model.IdArtista = id; // o id da rota é a fonte da verdade
        model.CaminhoFoto = artista.CaminhoFoto; // a tela mostra a foto atual se voltar com erro
        Normalizar(model);

        var spotifyId = await ValidarAsync(model, idAtual: id);

        if (!ModelState.IsValid)
        {
            return View(ViewFormulario, model);
        }

        artista.Nome = model.Nome;
        artista.Biografia = model.Biografia;
        artista.SpotifyId = spotifyId;
        artista.Excluido = model.Status == "inativo";

        // Sem foto nova = mantém a atual (inclusive a que veio do Importar do Spotify)
        if (model.Foto != null)
        {
            artista.CaminhoFoto = await SalvarFotoAsync(model.Foto);
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Artista {artista.Nome} atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Admin/Artista/Excluir/5 — exclusão lógica (artista passa a Inativo)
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

    // Valida o formulário e devolve o SpotifyId recortado do link (ou null se o campo veio vazio)
    private async Task<string?> ValidarAsync(ArtistaFormViewModel model, int idAtual)
    {
        string? spotifyId = null;

        if (model.LinkSpotify != null)
        {
            spotifyId = ExtrairSpotifyId(model.LinkSpotify);

            if (spotifyId == null)
            {
                ModelState.AddModelError(nameof(model.LinkSpotify), "Cole um link de artista do Spotify ou o ID (22 caracteres).");
            }
            // O índice único do SpotifyId vale também para artistas inativos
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

    // Aceita link (open.spotify.com/artist/ID), URI (spotify:artist:ID) ou o ID puro
    private static string? ExtrairSpotifyId(string texto)
    {
        var achou = Regex.Match(texto, @"artist[/:]([A-Za-z0-9]{22})");
        if (achou.Success) return achou.Groups[1].Value;

        return Regex.IsMatch(texto, "^[A-Za-z0-9]{22}$") ? texto : null;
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