using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;

namespace MusicHub.Controllers;

public class UsuarioController : Controller
{
    private const int UsuariosPorPagina = 10;

    private readonly AppDbContext _context;

    public UsuarioController(AppDbContext context)
    {
        _context = context;
    }

    // GET /Usuario?q=&status=&ordem=&pagina=
    [HttpGet]
    public async Task<IActionResult> Index(string? q, string? status, string? ordem, int pagina = 1)
    {
        q = q?.Trim();
        status = status is "ativo" or "inativo" ? status : null;
        ordem = ordem is "antigos" or "nome" ? ordem : "recentes";

        var usuarios = _context.Usuario.AsNoTracking();

        // Contagens das abas (Ativo = não excluído, Inativo = excluído)
        ViewBag.TotalTodos = await usuarios.CountAsync();
        ViewBag.TotalAtivos = await usuarios.CountAsync(u => !u.Excluido);
        ViewBag.TotalInativos = ViewBag.TotalTodos - ViewBag.TotalAtivos;

        if (!string.IsNullOrEmpty(q))
        {
            usuarios = usuarios.Where(u => u.Nome.Contains(q) || u.Email.Contains(q));
        }

        if (status == "ativo")
        {
            usuarios = usuarios.Where(u => !u.Excluido);
        }
        else if (status == "inativo")
        {
            usuarios = usuarios.Where(u => u.Excluido);
        }

        usuarios = ordem switch
        {
            "antigos" => usuarios.OrderBy(u => u.DataCadastro).ThenBy(u => u.IdUsuario),
            "nome" => usuarios.OrderBy(u => u.Nome).ThenBy(u => u.IdUsuario),
            _ => usuarios.OrderByDescending(u => u.DataCadastro).ThenByDescending(u => u.IdUsuario),
        };

        var totalFiltrado = await usuarios.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalFiltrado / (double)UsuariosPorPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        List<Usuario> lista = await usuarios
            .Skip((pagina - 1) * UsuariosPorPagina)
            .Take(UsuariosPorPagina)
            .ToListAsync();

        // Filtros atuais e paginação, usados pela view
        ViewBag.Busca = q;
        ViewBag.Status = status;
        ViewBag.Ordem = ordem;
        ViewBag.Pagina = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.TotalFiltrado = totalFiltrado;
        ViewBag.PrimeiroItem = totalFiltrado == 0 ? 0 : (pagina - 1) * UsuariosPorPagina + 1;
        ViewBag.UltimoItem = Math.Min(pagina * UsuariosPorPagina, totalFiltrado);

        return View("~/Views/Admin/Usuario/Usuario.cshtml", lista);
    }

    // POST /Usuario/Excluir/5 — exclusão lógica (usuário passa a Inativo)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var usuario = await _context.Usuario.FindAsync(id);

        if (usuario == null)
        {
            TempData["Erro"] = "Usuário não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        usuario.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Usuário {usuario.Nome} excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }
}
