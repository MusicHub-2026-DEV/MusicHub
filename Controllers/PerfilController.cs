using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// "Meu perfil": troca o nome e a foto de quem está logado ([Authorize] manda pro login)
[Authorize]
public class PerfilController : Controller
{
    // mesmos formatos e tamanho do cadastro e da capa da playlist
    private static readonly string[] ExtensoesFoto = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long TamanhoMaxFoto = 5 * 1024 * 1024;
    private const string PastaFotos = "/images/users/";

    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public PerfilController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // o id do usuário logado foi guardado no login (ClaimTypes.NameIdentifier, na LoginController)
    private int IdUsuarioLogado => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /Perfil
    public async Task<IActionResult> Index()
    {
        var usuario = await _context.Usuario.FindAsync(IdUsuarioLogado);

        if (usuario == null) return NotFound();

        return View(new PerfilViewModel { Nome = usuario.Nome, Email = usuario.Email, CaminhoFoto = usuario.CaminhoFoto });
    }

    // POST /Perfil
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(PerfilViewModel model)
    {
        var usuario = await _context.Usuario.FindAsync(IdUsuarioLogado);

        if (usuario == null) return NotFound();

        // se der erro, a tela volta mostrando o e-mail e a foto que estão no banco
        model.Email = usuario.Email;
        model.CaminhoFoto = usuario.CaminhoFoto;

        if (model.Foto != null)
        {
            var erro = ValidarFoto(model.Foto);
            if (erro != null) ModelState.AddModelError(nameof(model.Foto), erro);
        }

        if (!ModelState.IsValid) return View(model);

        usuario.Nome = model.Nome.Trim();

        string? fotoAntiga = null;
        if (model.Foto != null)
        {
            fotoAntiga = usuario.CaminhoFoto;
            usuario.CaminhoFoto = await SalvarFotoAsync(model.Foto);
        }

        await _context.SaveChangesAsync();
        ApagarFotoAntiga(fotoAntiga);

        await AtualizarLoginAsync(usuario);

        TempData["Sucesso"] = "Perfil atualizado.";
        return RedirectToAction(nameof(Index));
    }

    // O nome e a foto do cabeçalho vêm do cookie de login: refaz o cookie com os dados novos (as outras claims continuam iguais)
    private async Task AtualizarLoginAsync(Usuario usuario)
    {
        var claims = User.Claims
            .Where(c => c.Type != ClaimTypes.Name && c.Type != Avatar.ClaimFoto)
            .ToList();

        claims.Add(new Claim(ClaimTypes.Name, usuario.Nome));
        if (usuario.CaminhoFoto != null) claims.Add(new Claim(Avatar.ClaimFoto, usuario.CaminhoFoto));

        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidade));
    }

    // Confere formato e tamanho; devolve a mensagem de erro ou null se estiver tudo certo
    private static string? ValidarFoto(IFormFile foto)
    {
        var extensao = Path.GetExtension(foto.FileName).ToLowerInvariant();

        if (!ExtensoesFoto.Contains(extensao) || !foto.ContentType.StartsWith("image/"))
            return "Use uma imagem PNG, JPG ou WEBP.";

        if (foto.Length > TamanhoMaxFoto)
            return "A imagem deve ter no máximo 5 MB.";

        return null;
    }

    // Grava em wwwroot/images/users (a mesma pasta do cadastro) com nome aleatório
    private async Task<string> SalvarFotoAsync(IFormFile foto)
    {
        var pasta = Path.Combine(_env.WebRootPath, "images", "users");
        Directory.CreateDirectory(pasta);

        var nomeArquivo = Guid.NewGuid() + Path.GetExtension(foto.FileName).ToLowerInvariant();

        using (var stream = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
        {
            await foto.CopyToAsync(stream);
        }

        return PastaFotos + nomeArquivo;
    }

    // Só apaga o que está na nossa pasta de fotos de usuário
    private void ApagarFotoAntiga(string? caminho)
    {
        if (caminho == null || !caminho.StartsWith(PastaFotos)) return;

        var arquivo = Path.Combine(_env.WebRootPath, "images", "users", Path.GetFileName(caminho));

        if (System.IO.File.Exists(arquivo)) System.IO.File.Delete(arquivo);
    }
}
