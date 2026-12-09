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

    private readonly AppDbContext _context;

    public ArtistaAdminController(AppDbContext context)
    {
        _context = context;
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
    public async Task<IActionResult> Adicionar(ArtistaFormViewModel model)
    {
        Normalizar(model);

        await ValidarAsync(model, idAtual: 0);

        if (!ModelState.IsValid)
        {
            return View(ViewFormulario, model);
        }

        var artista = new Artista
        {
            Nome = model.Nome,
            Biografia = model.Biografia,
            SpotifyId = model.SpotifyId,
            Excluido = model.Status == "inativo",
        };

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
            SpotifyId = artista.SpotifyId,
            Status = artista.Excluido ? "inativo" : "ativo",
        });
    }

    // POST /Admin/Artista/Editar/5
    [HttpPost("Editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ArtistaFormViewModel model)
    {
        var artista = await _context.Artista.FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            TempData["Erro"] = "Artista não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        model.IdArtista = id; // o id da rota é a fonte da verdade
        Normalizar(model);

        await ValidarAsync(model, idAtual: id);

        if (!ModelState.IsValid)
        {
            return View(ViewFormulario, model);
        }

        artista.Nome = model.Nome;
        artista.Biografia = model.Biografia;
        artista.SpotifyId = model.SpotifyId;
        artista.Excluido = model.Status == "inativo";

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
        model.SpotifyId = string.IsNullOrWhiteSpace(model.SpotifyId) ? null : model.SpotifyId.Trim();
    }

    private async Task ValidarAsync(ArtistaFormViewModel model, int idAtual)
    {
        // O índice único do SpotifyId vale também para artistas inativos
        if (model.SpotifyId != null &&
            await _context.Artista.AnyAsync(a => a.SpotifyId == model.SpotifyId && a.IdArtista != idAtual))
        {
            ModelState.AddModelError(nameof(model.SpotifyId), "Já existe um artista com este ID do Spotify.");
        }
    }
}