using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MusicHub.Controllers
{
    [Authorize(Roles = "Administrador")]
    [Route("/Admin/Musica")]
    public class MusicaController : Controller
    {
        private const string ViewCadastrar = "~/Views/Admin/Musica/Cadastrar.cshtml";
        private const string ViewEditar = "~/Views/Admin/Musica/Editar.cshtml";
        private const string ViewLista = "~/Views/Admin/Musica/Index.cshtml";

        private readonly AppDbContext _context;

        private readonly IWebHostEnvironment _environment;

        public MusicaController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private async Task CarregarGeneros()
        {
            ViewBag.Generos = await _context.Genero.OrderBy(g => g.Nome).ToListAsync();
        }

        // idAlbumAtual: no Editar, mantém na lista o álbum da música mesmo que ele tenha sido excluído
        private async Task CarregarAlbuns(int? idAlbumAtual = null)
        {
            var albuns = await _context.Album.Include(a => a.IdArtista.Where(ar => !ar.Excluido)).Where(a => !a.Excluido || a.IdAlbum == idAlbumAtual).OrderBy(a => a.Nome).ToListAsync();

            ViewBag.Albuns = albuns;
            ViewBag.Artistas = albuns.SelectMany(a => a.IdArtista).DistinctBy(a => a.IdArtista).OrderBy(a => a.Nome).ToList();
        }

        private static string? ExtrairSpotifyId(string? texto, string tipo)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;

            var achou = Regex.Match(texto, $@"{tipo}[/:]([A-Za-z0-9]{{22}})");
            if (achou.Success) return achou.Groups[1].Value;

            return Regex.IsMatch(texto.Trim(), "^[A-Za-z0-9]{22}$") ? texto.Trim() : null;
        }

        private static int ConverterDuracao(string duracao)
        {
            var partes = duracao.Split(':');
            return int.Parse(partes[0]) * 60 + int.Parse(partes[1]);
        }

        private static string FormatarDuracao(int segundos) => $"{segundos / 60}:{segundos % 60:00}";

        [HttpGet("Cadastrar")]
        public async Task<IActionResult> Cadastrar()
        {
            await CarregarAlbuns();
            return View(ViewCadastrar, new MusicaCadastrarAdminViewModel());
        }

        [HttpPost("Cadastrar")]
        [RequestSizeLimit(52_428_800)]
        public async Task<IActionResult> Cadastrar(MusicaCadastrarAdminViewModel model)
        {
            bool albumExiste = await _context.Album.AnyAsync(a => a.IdAlbum == model.IdAlbum && !a.Excluido);

            if (!albumExiste)
                ModelState.AddModelError("IdAlbum", "Selecione um álbum válido");

            if (ModelState.GetFieldValidationState("Duracao") == ModelValidationState.Valid && ConverterDuracao(model.Duracao) <= 0)
                ModelState.AddModelError("Duracao", "A duração precisa ser maior que zero");

            string? spotifyId = null;
            Musica? excluida = null;

            if (model.Fonte == "spotify")
            {
                spotifyId = ExtrairSpotifyId(model.LinkSpotify, "track");

                if (spotifyId == null)
                    ModelState.AddModelError("LinkSpotify", "Cole um link de música do Spotify");

                else if (await _context.Musica.AnyAsync(m => m.SpotifyId == spotifyId && !m.Excluido))
                    ModelState.AddModelError("LinkSpotify", "Essa música já está cadastrada");

                else
                    excluida = await _context.Musica.FirstOrDefaultAsync(m => m.SpotifyId == spotifyId);
            }
            else if (model.Fonte == "arquivo")
            {
                if (model.Audio == null)
                    ModelState.AddModelError("Audio", "Selecione o arquivo de áudio");

                else if (Path.GetExtension(model.Audio.FileName).ToLower() != ".mp3")
                    ModelState.AddModelError("Audio", "Formato de áudio inválido, envie um MP3");
            }
            else
                ModelState.AddModelError("Fonte", "Fonte de áudio inválida");

            await ValidarFaixa(model, excluida?.IdMusica ?? 0);

            if (!ModelState.IsValid)
            {
                await CarregarAlbuns();
                return View(ViewCadastrar, model);
            }

            // a mesma música excluída antes volta a valer, com os dados novos (o SpotifyId é único no banco)
            var musica = excluida ?? new Musica { DataCadastro = DateTime.Now };
            musica.IdAlbum = model.IdAlbum!.Value;
            musica.Nome = model.Nome;
            musica.NumeroFaixa = model.NumeroFaixa!.Value;
            musica.Duracao = ConverterDuracao(model.Duracao);
            musica.Explicito = model.Explicito;
            musica.SpotifyId = spotifyId;
            musica.Excluido = false;

            if (model.Fonte == "arquivo")
            {
                var pasta = Path.Combine(_environment.WebRootPath, "audios", "musica");
                Directory.CreateDirectory(pasta);

                var nomeArquivo = Guid.NewGuid().ToString() + ".mp3";
                var caminho = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(caminho, FileMode.Create))
                {
                    await model.Audio!.CopyToAsync(stream);
                }

                musica.CaminhoAudio = "/audios/musica/" + nomeArquivo;
            }

            if (excluida == null)
                _context.Musica.Add(musica);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Música cadastrada com sucesso";
            return RedirectToAction("Index");
        }

        [HttpGet("Editar/{id:int}")]
        public async Task<IActionResult> Editar(int id)
        {
            var musica = await _context.Musica.FirstOrDefaultAsync(m => m.IdMusica == id && !m.Excluido);

            if (musica == null)
                return NaoEncontrada();

            await CarregarAlbuns(musica.IdAlbum);

            var model = new MusicaCadastrarAdminViewModel
            {
                IdMusica = musica.IdMusica,
                Nome = musica.Nome,
                IdAlbum = musica.IdAlbum,
                NumeroFaixa = musica.NumeroFaixa,
                Duracao = FormatarDuracao(musica.Duracao),
                Explicito = musica.Explicito,
                Fonte = musica.SpotifyId != null ? "spotify" : "arquivo",
                LinkSpotify = musica.SpotifyId != null ? "https://open.spotify.com/track/" + musica.SpotifyId : null,
                CaminhoAudio = musica.CaminhoAudio
            };
            return View(ViewEditar, model);
        }

        [HttpPost("Editar/{id:int}")]
        [RequestSizeLimit(52_428_800)]
        public async Task<IActionResult> Editar(int id, MusicaCadastrarAdminViewModel model)
        {
            // vale o id da rota (/Admin/Musica/Editar/5), não o campo escondido do formulário
            model.IdMusica = id;

            var musica = await _context.Musica.FirstOrDefaultAsync(m => m.IdMusica == id && !m.Excluido);

            if (musica == null)
                return NaoEncontrada();

            model.CaminhoAudio = musica.CaminhoAudio;

            bool albumExiste = await _context.Album.AnyAsync(a => a.IdAlbum == model.IdAlbum && (!a.Excluido || a.IdAlbum == musica.IdAlbum));

            if (!albumExiste)
                ModelState.AddModelError("IdAlbum", "Selecione um álbum válido");

            if (ModelState.GetFieldValidationState("Duracao") == ModelValidationState.Valid && ConverterDuracao(model.Duracao) <= 0)
                ModelState.AddModelError("Duracao", "A duração precisa ser maior que zero");

            string? spotifyId = null;

            if (model.Fonte == "spotify")
            {
                spotifyId = ExtrairSpotifyId(model.LinkSpotify, "track");

                if (spotifyId == null)
                    ModelState.AddModelError("LinkSpotify", "Cole um link de música do Spotify");

                else if (await _context.Musica.AnyAsync(m => m.SpotifyId == spotifyId && m.IdMusica != model.IdMusica))
                    ModelState.AddModelError("LinkSpotify", "Essa música já está cadastrada");
            }
            else if (model.Fonte == "arquivo")
            {
                if (model.Audio == null && musica.CaminhoAudio == null)
                    ModelState.AddModelError("Audio", "Selecione o arquivo de áudio");

                else if (model.Audio != null && Path.GetExtension(model.Audio.FileName).ToLower() != ".mp3")
                    ModelState.AddModelError("Audio", "Formato de áudio inválido, envie um MP3");
            }
            else
                ModelState.AddModelError("Fonte", "Fonte de áudio inválida");

            await ValidarFaixa(model, id);

            if (!ModelState.IsValid)
            {
                await CarregarAlbuns(musica.IdAlbum);
                return View(ViewEditar, model);
            }

            musica.Nome = model.Nome;
            musica.IdAlbum = model.IdAlbum!.Value;
            musica.NumeroFaixa = model.NumeroFaixa!.Value;
            musica.Duracao = ConverterDuracao(model.Duracao);
            musica.Explicito = model.Explicito;

            if (model.Fonte == "spotify")
            {
                musica.SpotifyId = spotifyId;
                musica.CaminhoAudio = null;
            }
            else
            {
                musica.SpotifyId = null;

                if (model.Audio != null)
                {
                    var pasta = Path.Combine(_environment.WebRootPath, "audios", "musica");
                    Directory.CreateDirectory(pasta);

                    var nomeArquivo = Guid.NewGuid().ToString() + ".mp3";
                    var caminho = Path.Combine(pasta, nomeArquivo);

                    using (var stream = new FileStream(caminho, FileMode.Create))
                    {
                        await model.Audio.CopyToAsync(stream);
                    }

                    musica.CaminhoAudio = "/audios/musica/" + nomeArquivo;
                }
            }

            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Música atualizada com sucesso";

            return RedirectToAction("Index");
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string? q, int? genero, string? fonte, string? ordem, string? status)
        {
            var musicas = _context.Musica.Include(m => m.IdAlbumNavigation).ThenInclude(a => a.IdGeneroNavigation);
            var consulta = musicas.Where(m => !m.Excluido && !m.IdAlbumNavigation.Excluido);

            int totalTodas = await consulta.CountAsync();
            int totalLancadas = await consulta.CountAsync(m => m.IdAlbumNavigation.Lancado);
            int totalInativas = await _context.Musica.CountAsync(m => m.Excluido);

            if (status == "inativo")
                consulta = musicas.Where(m => m.Excluido);

            if (!string.IsNullOrWhiteSpace(q))
                consulta = consulta.Where(m => m.Nome.Contains(q) || m.IdAlbumNavigation.Nome.Contains(q));

            if (genero.HasValue)
                consulta = consulta.Where(m => m.IdAlbumNavigation.IdGenero == genero.Value);

            if (fonte == "spotify")
                consulta = consulta.Where(m => m.SpotifyId != null);
            else if (fonte == "arquivo")
                consulta = consulta.Where(m => m.CaminhoAudio != null);

            if (status == "lancado")
                consulta = consulta.Where(m => m.IdAlbumNavigation.Lancado);
            else if (status == "nao-lancado")
                consulta = consulta.Where(m => !m.IdAlbumNavigation.Lancado);

            consulta = ordem switch
            {
                "antigas" => consulta.OrderBy(m => m.DataCadastro),
                "titulo" => consulta.OrderBy(m => m.Nome),
                _ => consulta.OrderByDescending(m => m.DataCadastro)
            };

            await CarregarGeneros();

            ViewBag.Busca = q;
            ViewBag.Genero = genero;
            ViewBag.Fonte = fonte;
            ViewBag.Ordem = ordem;
            ViewBag.Status = status;
            ViewBag.TotalTodas = totalTodas;
            ViewBag.TotalLancadas = totalLancadas;
            ViewBag.TotalNaoLancadas = totalTodas - totalLancadas;
            ViewBag.TotalInativas = totalInativas;

            return View(ViewLista, await consulta.ToListAsync());
        }

        [HttpPost("Excluir/{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var musica = await _context.Musica.FirstOrDefaultAsync(m => m.IdMusica == id && !m.Excluido);

            if (musica == null)
                return NaoEncontrada();

            musica.Excluido = true;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Música excluída com sucesso";

            return RedirectToAction("Index");
        }

        [HttpPost("Reativar/{id:int}")]
        public async Task<IActionResult> Reativar(int id)
        {
            var musica = await _context.Musica.Include(m => m.IdAlbumNavigation).FirstOrDefaultAsync(m => m.IdMusica == id && m.Excluido);

            if (musica == null)
                return NaoEncontrada();

            if (musica.IdAlbumNavigation.Excluido)
                TempData["Erro"] = $"Reative antes o álbum {musica.IdAlbumNavigation.Nome}.";
            else if (await _context.Musica.AnyAsync(m => m.IdAlbum == musica.IdAlbum && m.NumeroFaixa == musica.NumeroFaixa && !m.Excluido))
                TempData["Erro"] = $"O álbum já tem outra música na faixa {musica.NumeroFaixa}. Edite essa faixa antes de reativar.";
            else
            {
                musica.Excluido = false;
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = $"Música {musica.Nome} reativada com sucesso";
            }

            return RedirectToAction("Index", new { status = "inativo" });
        }

        // Duas músicas ativas não podem ter o mesmo número de faixa no mesmo álbum
        private async Task ValidarFaixa(MusicaCadastrarAdminViewModel model, int idAtual)
        {
            if (model.IdAlbum == null || model.NumeroFaixa == null) return;

            if (await _context.Musica.AnyAsync(m => m.IdAlbum == model.IdAlbum && m.NumeroFaixa == model.NumeroFaixa && !m.Excluido && m.IdMusica != idAtual))
                ModelState.AddModelError("NumeroFaixa", "Esse álbum já tem uma música com esse número de faixa");
        }

        private IActionResult NaoEncontrada()
        {
            TempData["Erro"] = "Música não encontrada.";
            return RedirectToAction("Index");
        }

    }
}
