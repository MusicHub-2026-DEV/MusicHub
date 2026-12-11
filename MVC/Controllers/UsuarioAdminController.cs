using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

/// <summary>
/// CRUD de usuários do painel admin (/Admin/Usuario).
/// </summary>
[Authorize(Roles = "Administrador")]
[Route("Admin/Usuario")]
public class UsuarioAdminController : Controller
{
    private const int UsuariosPorPagina = 10;
    private const string ViewLista = "~/Views/Admin/Usuario/Usuario.cshtml";
    private const string ViewFormulario = "~/Views/Admin/Usuario/Formulario.cshtml";

    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioAdminController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    // GET /Admin/Usuario?q=&status=&perfil=&ordem=&pagina=
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? status, string? perfil, string? ordem, int pagina = 1)
    {
        q = q?.Trim();
        status = status is "ativo" or "inativo" ? status : null;
        perfil = perfil is "administrador" or "usuario" ? perfil : null;
        ordem = ordem is "antigos" or "nome" ? ordem : "recentes";

        var usuarios = _context.Usuario.AsNoTracking();

        var model = new UsuarioAdminViewModel
        {
            Busca = q,
            Status = status,
            Perfil = perfil,
            Ordem = ordem,
            // Contagens das abas (Ativo = não excluído, Inativo = excluído)
            TotalTodos = await usuarios.CountAsync(),
            TotalAtivos = await usuarios.CountAsync(u => !u.Excluido),
        };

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

        if (perfil == "administrador")
        {
            usuarios = usuarios.Where(u => u.Administrador != null);
        }
        else if (perfil == "usuario")
        {
            usuarios = usuarios.Where(u => u.Administrador == null);
        }

        usuarios = ordem switch
        {
            "antigos" => usuarios.OrderBy(u => u.DataCadastro).ThenBy(u => u.IdUsuario),
            "nome" => usuarios.OrderBy(u => u.Nome).ThenBy(u => u.IdUsuario),
            _ => usuarios.OrderByDescending(u => u.DataCadastro).ThenByDescending(u => u.IdUsuario),
        };

        model.TotalFiltrado = await usuarios.CountAsync();
        model.TotalPaginas = Math.Max(1, (int)Math.Ceiling(model.TotalFiltrado / (double)UsuariosPorPagina));
        model.Pagina = Math.Clamp(pagina, 1, model.TotalPaginas);
        model.PrimeiroItem = model.TotalFiltrado == 0 ? 0 : (model.Pagina - 1) * UsuariosPorPagina + 1;
        model.UltimoItem = Math.Min(model.Pagina * UsuariosPorPagina, model.TotalFiltrado);

        model.Itens = await usuarios
            .Skip((model.Pagina - 1) * UsuariosPorPagina)
            .Take(UsuariosPorPagina)
            .Select(u => new UsuarioAdminItem
            {
                IdUsuario = u.IdUsuario,
                Nome = u.Nome,
                Email = u.Email,
                CaminhoFoto = u.CaminhoFoto,
                DataCadastro = u.DataCadastro,
                Excluido = u.Excluido,
                EhAdmin = u.Administrador != null,
            })
            .ToListAsync();

        return View(ViewLista, model);
    }

    // GET /Admin/Usuario/Adicionar
    [HttpGet("Adicionar")]
    public IActionResult Adicionar()
    {
        return View(ViewFormulario, new UsuarioFormViewModel());
    }

    // POST /Admin/Usuario/Adicionar
    [HttpPost("Adicionar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adicionar(UsuarioFormViewModel model)
    {
        model.Nome = model.Nome?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(model.Senha))
        {
            ModelState.AddModelError(nameof(model.Senha), "Informe a senha.");
        }

        if (await _context.Usuario.AnyAsync(u => u.Email == model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Já existe um usuário com este e-mail.");
        }

        if (!ModelState.IsValid)
        {
            return View(ViewFormulario, model);
        }

        var usuario = new Usuario
        {
            Nome = model.Nome,
            Email = model.Email,
            Excluido = model.Status == "inativo",
        };
        usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha!);

        if (model.Perfil == "administrador")
        {
            // NivelAcesso e DataPromocao usam o valor padrão do banco
            usuario.Administrador = new Administrador();
        }

        _context.Usuario.Add(usuario);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Usuário {usuario.Nome} cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Admin/Usuario/Editar/5
    [HttpGet("Editar/{id:int}")]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario
            .AsNoTracking()
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            TempData["Erro"] = "Usuário não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        return View(ViewFormulario, new UsuarioFormViewModel
        {
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Perfil = usuario.Administrador != null ? "administrador" : "usuario",
            Status = usuario.Excluido ? "inativo" : "ativo",
        });
    }

    // POST /Admin/Usuario/Editar/5
    [HttpPost("Editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, UsuarioFormViewModel model)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            TempData["Erro"] = "Usuário não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        model.IdUsuario = id; // o id da rota é a fonte da verdade
        model.Nome = model.Nome?.Trim() ?? string.Empty;
        model.Email = model.Email?.Trim() ?? string.Empty;

        if (await _context.Usuario.AnyAsync(u => u.Email == model.Email && u.IdUsuario != id))
        {
            ModelState.AddModelError(nameof(model.Email), "Já existe um usuário com este e-mail.");
        }

        var seraAdmin = model.Perfil == "administrador";
        var seraAtivo = model.Status == "ativo";

        var motivo = await MotivoParaNaoRetirarAdminAsync(usuario, seraAtivo, seraAdmin);
        if (motivo != null)
        {
            ModelState.AddModelError(string.Empty, motivo);
        }

        if (!ModelState.IsValid)
        {
            return View(ViewFormulario, model);
        }

        usuario.Nome = model.Nome;
        usuario.Email = model.Email;
        usuario.Excluido = !seraAtivo;

        if (!string.IsNullOrWhiteSpace(model.Senha))
        {
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
        }

        if (seraAdmin && usuario.Administrador == null)
        {
            usuario.Administrador = new Administrador();
        }
        else if (!seraAdmin && usuario.Administrador != null)
        {
            _context.Administrador.Remove(usuario.Administrador);
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Usuário {usuario.Nome} atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Admin/Usuario/Excluir/5 — exclusão lógica (usuário passa a Inativo)
    [HttpPost("Excluir/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            TempData["Erro"] = "Usuário não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        var motivo = await MotivoParaNaoRetirarAdminAsync(usuario, continuaAtivo: false, continuaAdmin: true);
        if (motivo != null)
        {
            TempData["Erro"] = motivo;
            return RedirectToAction(nameof(Index));
        }

        usuario.Excluido = true;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Usuário {usuario.Nome} excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    // Impede que o painel fique sem acesso: bloqueia desativar ou rebaixar a própria conta
    // e o último administrador ativo. Retorna a mensagem de erro ou null se pode seguir.
    private async Task<string?> MotivoParaNaoRetirarAdminAsync(Usuario usuario, bool continuaAtivo, bool continuaAdmin)
    {
        var eraAdminAtivo = usuario.Administrador != null && !usuario.Excluido;
        if (!eraAdminAtivo || (continuaAtivo && continuaAdmin))
        {
            return null;
        }

        if (usuario.IdUsuario.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            return "Você não pode desativar nem remover o perfil de administrador da sua própria conta.";
        }

        var adminsAtivos = await _context.Administrador.CountAsync(a => !a.IdUsuarioNavigation.Excluido);
        if (adminsAtivos <= 1)
        {
            return "Este é o último administrador ativo. Promova outro usuário antes de continuar.";
        }

        return null;
    }
}