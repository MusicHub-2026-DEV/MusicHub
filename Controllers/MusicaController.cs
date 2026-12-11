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
            var albuns = await _context.Album.Include(a => a.IdArtista).Where(a => !a.Excluido || a.IdAlbum == idAlbumAtual).OrderBy(a => a.Nome).ToListAsync();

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

            if (model.Fonte == "spotify")
            {
                spotifyId = ExtrairSpotifyId(model.LinkSpotify, "track");

                if (spotifyId == null)
                    ModelState.AddModelError("LinkSpotify", "Cole um link de música do Spotify");

                else if (await _context.Musica.AnyAsync(m => m.SpotifyId == spotifyId))
                    ModelState.AddModelError("LinkSpotify", "Essa música já está cadastrada");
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

            if (!ModelState.IsValid)
            {
                await CarregarAlbuns();
                return View(ViewCadastrar, model);
            }

            Musica musica = new Musica
            {
                IdAlbum = model.IdAlbum!.Value,
                Nome = model.Nome,
                NumeroFaixa = model.NumeroFaixa!.Value,
                Duracao = ConverterDuracao(model.Duracao),
                Explicito = model.Explicito,
                SpotifyId = spotifyId,
                DataCadastro = DateTime.Now,
                Excluido = false
            };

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
                return NotFound();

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
        public async Task<IActionResult> Editar(MusicaCadastrarAdminViewModel model)
        {
            var musica = await _context.Musica.FirstOrDefaultAsync(m => m.IdMusica == model.IdMusica && !m.Excluido);

            if (musica == null)
                return NotFound();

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
            var consulta = _context.Musica
                .Include(m => m.IdAlbumNavigation).ThenInclude(a => a.IdGeneroNavigation)
                .Where(m => !m.Excluido)
                .AsQueryable();

            int totalTodas = await consulta.CountAsync();
            int totalLancadas = await consulta.CountAsync(m => m.IdAlbumNavigation.Lancado);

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

            var musicas = await consulta.ToListAsync();

            return View(ViewLista, musicas);
        }

        [HttpPost("Excluir/{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var musica = await _context.Musica.FirstOrDefaultAsync(m => m.IdMusica == id && !m.Excluido);

            if (musica == null)
                return NotFound();

            musica.Excluido = true;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Música excluída com sucesso";

            return RedirectToAction("Index");
        }

    }
}
