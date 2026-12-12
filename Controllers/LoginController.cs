using System.Security.Claims;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.Services;
using MusicHub.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace MusicHub.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public LoginController(AppDbContext context, IWebHostEnvironment env, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _env = env;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Quem já está logado não precisa da tela de login (e não pode criar outra conta sem sair antes)
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginCadastroViewModel());
        }

        // Volta para a página que pediu o login (ex.: a do artista, ao clicar em Seguir).
        // O IsLocalUrl só aceita endereço do próprio site, para ninguém usar o nosso login para mandar o usuário a um site falso.
        private IActionResult Voltar(string? returnUrl)
        {
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Index([Bind(Prefix = "Login")] LoginViewModel model, string? returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(new LoginCadastroViewModel { Login = model });
            }

            Usuario? usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.Excluido == false);

            if (usuario == null)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos.");
                return View(new LoginCadastroViewModel { Login = model });
            }

            var resultadoSenha = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.Senha,
                model.Senha
            );

            if (resultadoSenha == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "E-mail ou senha inválidos.");
                return View(new LoginCadastroViewModel { Login = model });
            }

            if (resultadoSenha == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

                await _context.SaveChangesAsync();
            }

            bool administrador = await _context.Administrador
                .AnyAsync(a => a.IdUsuario == usuario.IdUsuario);

            string tipoUsuario = administrador ? "Administrador" : "Usuario";

            await EntrarAsync(usuario, tipoUsuario);

            return Voltar(returnUrl);
        }

        private async Task EntrarAsync(Usuario usuario, string tipoUsuario)
        {
            var claims = new List<Claim>
            {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),

            new Claim(ClaimTypes.Name, usuario.Nome),

            new Claim(ClaimTypes.Email, usuario.Email),

            new Claim(ClaimTypes.Role, tipoUsuario)
            };

            // a foto aparece no canto do cabeçalho sem precisar ir ao banco a cada página
            if (usuario.CaminhoFoto != null) claims.Add(new Claim(Avatar.ClaimFoto, usuario.CaminhoFoto));

            var identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar([Bind(Prefix = "Cadastro")] CadastrarViewModel model, string? returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", new LoginCadastroViewModel { Cadastro = model });
            }

            var userExiste = await _context.Usuario
                .AnyAsync(u => u.Email == model.Email);

            if (userExiste)
            {
                ModelState.AddModelError("Cadastro.Email", "Este e-mail já está cadastrado.");
                return View("Index", new LoginCadastroViewModel { Cadastro = model });
            }

            if (model.Foto != null)
            {
                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

                string[] valid = { ".jpg", ".jpeg", ".png", ".webp" };

                if (!valid.Contains(extensao))
                {
                    ModelState.AddModelError("Cadastro.Foto", "Formato de imagem inválido");
                    return View("Index", new LoginCadastroViewModel { Cadastro = model });
                }

                // Mesmo limite da foto de artista e da capa de playlist
                if (model.Foto.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError("Cadastro.Foto", "A foto deve ter no máximo 5 MB.");
                    return View("Index", new LoginCadastroViewModel { Cadastro = model });
                }
            }

            Usuario user = new Usuario
            {
                Nome = model.Nome,
                Email = model.Email,
                DataCadastro = DateTime.Now,
                Excluido = false
            };

            user.Senha = _passwordHasher.HashPassword(user, model.Senha);

            if (model.Foto != null)
            {
                var folder = Path.Combine(_env.WebRootPath, "images", "users");

                Directory.CreateDirectory(folder);

                var extension = Path.GetExtension(model.Foto.FileName).ToLower();
                var fileName = Guid.NewGuid().ToString() + extension;

                var dir = Path.Combine(folder, fileName);

                using (var stream = new FileStream(dir, FileMode.Create))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                user.CaminhoFoto = "/images/users/" + fileName;
            }

            // toda conta nova já nasce com a playlist padrão "Músicas Curtidas" (salva junto com o usuário)
            user.Playlist.Add(MusicasCurtidasService.NovaPlaylist());

            _context.Usuario.Add(user);

            await _context.SaveChangesAsync();

            await EntrarAsync(user, "Usuario");

            return Voltar(returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index", "Login");
        }

        [HttpGet]
        public IActionResult AcessoNegado()
        {
            return View();
        }
    }
}