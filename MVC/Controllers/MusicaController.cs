using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BiblioTec.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuarioController : Controller
    {

        private readonly AppDbContext _context;

        private readonly IWebHostEnvironment _environment;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(AppDbContext context, IWebHostEnvironment environment, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _environment = environment;
            _passwordHasher = passwordHasher;
        }

        // Carrega os cursos cadastrado no banco de dados
        // o ViewBag utiliza tipagem dinamica, permitindo criar e acessar as propriedades sem precisar realizar uma conversão explicita de tipo
        private async Task CarregarCursos()
        {
            ViewBag.Cursos = await _context.Curso.OrderBy(c => c.Nome).ToListAsync();
        }


        [HttpGet]
        public async Task<IActionResult> Cadastrar()
        {
            await CarregarCursos();
            return View(new CadastrarUsuarioViewModel()); //Retorna a View com uma view model vazia. Por boas praticas é legal retornar a view model para garantir que o model seja inicializado
        }

        [HttpPost]

        public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
        {
            if (model.TipoUsuario != "Aluno" && model.TipoUsuario != "Administrador")
                ModelState.AddModelError("TipoUsuario", "Tipo de usuario invalido.");

            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email);

            if (emailExiste)
                ModelState.AddModelError("Email", "Este e-mail já esta cadastrado");

            if (model.TipoUsuario == "Aluno")
            {
                if (string.IsNullOrWhiteSpace(model.Matricula))
                    ModelState.AddModelError("Matricula", "informe a matricula");
                else
                {
                    bool matriculaExiste = await _context.Aluno.AnyAsync(a => a.Matricula == model.Matricula);

                    if (matriculaExiste)
                        ModelState.AddModelError("Matricula", "Esta matricula ja está cadastrada");
                }
                if (!model.DataNascimento.HasValue)
                    ModelState.AddModelError("DataNascimento", "Informe a data de nascimento");

                else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
                    ModelState.AddModelError("DataNascimento", "informe uma data de nascimento menor que a data atual");

                bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso);

                if (!cursoExiste)
                    ModelState.AddModelError("IdCurso", "informe um curso valido");
            }
            // Valida o tipo de usuario
            if (model.TipoUsuario == "Administrador")
            {
                if (string.IsNullOrWhiteSpace(model.NIF))
                    ModelState.AddModelError("NIF", "informe um NIF");

                else
                {
                    bool nifExiste = await _context.Administrador.AnyAsync(a => a.NIF == model.NIF);

                    if (nifExiste)
                        ModelState.AddModelError("NIF", "Esse NIF está cadastrado");
                }
            }


            if (model.Foto != null)
            {
                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
                string[] extensoespermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

                if (!extensoespermitidas.Contains(extensao))
                    ModelState.AddModelError("Foto", "Formato de imagem invalido");

            }

            if (!ModelState.IsValid) //Verifica se existem erros de validação
            {
                await CarregarCursos(); // Temos que carregar os cursos novamente, pois o viewbag não mantem os dados entre as requisições
                return View(model);
            }

            Usuario usuario = new Usuario
            {
                Nome = model.Nome,
                Email = model.Email,
                DataCadastro = DateTime.Now,
                Excluido = false,
            };

            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

            if (model.Foto != null)
            {
                // Define a pasta onde as fotos serão armazenadas
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuario"); // _environment.WebRootPath: retorna o caminjo fisico da pasta wwwroot e o Path.Combine combia os caminhos
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

                var nomeArquivo = Guid.NewGuid().ToString() + extensao;

                var caminho = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(caminho, FileMode.Create))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                usuario.CaminhoFoto = "/imgs/usuario/" + nomeArquivo;
            }
            _context.Usuario.Add(usuario);

            if (model.TipoUsuario == "Aluno")
            {
                Aluno aluno = new Aluno
                {
                    IdAlunoNavigation = usuario,
                    Matricula = model.Matricula!,
                    Celular = model.Celular,
                    DataNascimento = model.DataNascimento!.Value,
                    IdCurso = model.IdCurso!.Value,
                    EmailVerificado = false
                };
                _context.Aluno.Add(aluno);
            }
            if (model.TipoUsuario == "Administrador")
            {
                Administrador administrador = new Administrador
                {
                    IdAdministradorNavigation = usuario,
                    NIF = model.NIF!,
                    NivelAcesso = 1
                };
                _context.Administrador.Add(administrador);
            }
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Usuario cadastrado com sucesso"; // Armazena uma mensagem temporaria de sucesso

            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> Index(string? busca, int? idCurso, string? tipoUsuario, bool? excluido)
        {
            var consulta = _context.Usuario.Include(u => u.Aluno).ThenInclude(a => a!.IdCursoNavigation).Include(u => u.Administrador).AsQueryable();

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(u => u.Nome.Contains(busca) || u.Email.Contains(busca) || (u.Aluno != null && u.Aluno.IdCursoNavigation.Nome.Contains(busca)));

            if (idCurso.HasValue)
                consulta = consulta.Where(u => u.Aluno != null && u.Aluno.IdCurso == idCurso.Value);

            if (tipoUsuario == "Aluno")
                consulta = consulta.Where(u => u.Aluno != null);

            else if (tipoUsuario == "Administrador")
                consulta = consulta.Where(u => u.Administrador != null);

            // Filtra pelo status do usuario

            if (excluido.HasValue)
                consulta = consulta.Where((u => u.Excluido == excluido.Value));

            await CarregarCursos();

            ViewBag.Busca = busca;
            ViewBag.IdCurso = idCurso;
            ViewBag.TipoUsuario = tipoUsuario;
            ViewBag.Excluido = excluido;

            var usuarios = await consulta.OrderBy(u => u.Nome).ToListAsync();

            return View(usuarios); // Retorna uma tela de listagem de usuarios com os usuarios encontrados (com filtro ou não )                

        }

        [HttpPost]

        public async Task<IActionResult> Excluir(int id)
        {
            var idUsuarioLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (idUsuarioLogado == id.ToString())
            {
                TempData["Erro"] = "Voce não pode excluir sua propria conta";

            }

            var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            usuario.Excluido = true;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Usuario excluido com sucesso";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _context.Usuario.Include(u => u.Aluno).Include(u => u.Administrador).FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            await CarregarCursos();

            var model = new EditarUsuarioViewModel
            {
                IdUsuario = usuario.IdUsuario,
                Nome = usuario.Nome,
                Email = usuario.Email,
                CaminhoFoto = usuario.CaminhoFoto,
                TipoUsuario = usuario.Administrador != null ? "Administrador" : "Aluno",
                Celular = usuario.Aluno?.Celular,
                DataNascimento = usuario.Aluno?.DataNascimento,
                Matricula = usuario.Aluno?.Matricula,
                IdCurso = usuario.Aluno?.IdCurso,
                NIF = usuario.Administrador?.NIF
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
        {
            var usuario = await _context.Usuario.Include(u => u.Aluno).Include(u => u.Administrador).FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);

            if (usuario == null)
                return NotFound();

            model.TipoUsuario = usuario.Administrador != null ? "Administrador" : "Aluno";
            model.CaminhoFoto = usuario.CaminhoFoto;

            bool emailExiste = await _context.Usuario.AnyAsync(u => u.Email == model.Email && u.IdUsuario != model.IdUsuario);

            if (emailExiste)
                ModelState.AddModelError("Email", "Este e-mail já esta cadastrado");

            if (usuario.Aluno != null)
            {
                if (string.IsNullOrWhiteSpace(model.Matricula))
                    ModelState.AddModelError("Matricula", "informe a matricula");
                else
                {
                    bool matriculaExiste = await _context.Aluno.AnyAsync(a => a.Matricula == model.Matricula && a.IdAluno != model.IdUsuario);

                    if (matriculaExiste)
                        ModelState.AddModelError("Matricula", "Esta matricula ja existe");

                if (!model.DataNascimento.HasValue)
                        ModelState.AddModelError("DataNascimento", "Data de nascimento invalida");
                    else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Now))
                        ModelState.AddModelError("DataNascimento", "A data de nascimento precisa ser menor que a data atual");

                    bool cursoExiste = await _context.Curso.AnyAsync(c => c.IdCurso == model.IdCurso);

                    if (!cursoExiste)
                        ModelState.AddModelError("IdCurso", "Selecione um curso valido");
                } 

            }
                    if (usuario.Administrador != null)
                    {
                        if (string.IsNullOrWhiteSpace(model.NIF))
                            ModelState.AddModelError("NIF", "informe um NIF");
                        else
                        {
                            bool nifExiste = await _context.Administrador.AnyAsync(a => a.NIF == model.NIF && a.IdAdministrador != model.IdUsuario);

                            if (nifExiste)
                                ModelState.AddModelError("NIF", "Esse NIF já está cadastrado");
                        }
                    }
              if (model.Foto != null)
            {
                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
                string[] extensoespermitidas = { ".jpg", ".jpeg", ".png", ".webp"};

                if (!extensoespermitidas.Contains(extensao))
                    ModelState.AddModelError("Foto", "Formato de imagem invalido");
            }

            if (!ModelState.IsValid) //Verifica se existem erros de validação
            {
                await CarregarCursos(); // Temos que carregar os cursos novamente, pois o viewbag não mantem os dados entre as requisições
                return View(model);
            }

            usuario.Nome = model.Nome;
            usuario.Email = model.Email;

            if(!string.IsNullOrWhiteSpace(model.Senha))
            {
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);
            }

            if(usuario.Aluno != null)
            {
                usuario.Aluno.Celular = model.Celular;
                usuario.Aluno.DataNascimento = model.DataNascimento!.Value;
                usuario.Aluno.Matricula = model.Matricula!;
                usuario.Aluno.IdCurso = model.IdCurso!.Value;
            }

            if(usuario.Administrador != null)
                usuario.Administrador.NIF = model.NIF!;

            if (model.Foto != null)
            {
                // Define a pasta onde as fotos serão armazenadas
                var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuario"); // _environment.WebRootPath: retorna o caminjo fisico da pasta wwwroot e o Path.Combine combia os caminhos
                Directory.CreateDirectory(pasta);

                var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

                var nomeArquivo = Guid.NewGuid().ToString() + extensao;

                var caminho = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(caminho, FileMode.Create))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                usuario.CaminhoFoto = "/imgs/usuario/" + nomeArquivo;
            }

            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Usuario atualizado com sucesso";
            
            return RedirectToAction("Index");

        }




    }
}