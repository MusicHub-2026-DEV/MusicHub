using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// TODO: ativar [Authorize(Roles = "Administrador")] quando o Login estiver pronto
// (hoje não existe tela de login, então o painel está aberto).
public class UsuarioController : Controller
{
    private const int UsuariosPorPagina = 10;
    private const string ViewLista = "~/Views/Admin/Usuario/Usuario.cshtml";
    private const string ViewFormulario = "~/Views/Admin/Usuario/Formulario.cshtml";

    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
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

        return View(ViewLista, lista);
    }

    // GET /Usuario/Adicionar
    [HttpGet]
    public IActionResult Adicionar()
    {
        return View(ViewFormulario, new UsuarioFormViewModel());
    }

    // POST /Usuario/Adicionar
    [HttpPost]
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

    // GET /Usuario/Editar/5
    [HttpGet]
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

    // POST /Usuario/Editar/5
    [HttpPost]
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

    // POST /Usuario/Excluir/5 — exclusão lógica (usuário passa a Inativo)
    [HttpPost]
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