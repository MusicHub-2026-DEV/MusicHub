using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.Services.Spotify;
using MusicHub.ViewModels;

namespace MusicHub.Controllers
{
    [Authorize(Roles = "Administrador")]
    [Route("Admin/Album")]
    public class AlbumAdminController : Controller
    {
        private const string ViewLista = "~/Views/Admin/Album/Index.cshtml";
        private const string ViewCadastrar = "~/Views/Admin/Album/Cadastrar.cshtml";
        private const string ViewEditar = "~/Views/Admin/Album/Editar.cshtml";

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AlbumAdminController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        private async Task CarregarGeneros()
        {
            ViewBag.Generos = await _context.Genero.OrderBy(g => g.Nome).ToListAsync();
        }

        private async Task CarregarArtista(List<int>? idArtistaAtual = null)
        {
            idArtistaAtual ??= new List<int>();
            ViewBag.Artistas = await _context.Artista.Where(a => !a.Excluido || idArtistaAtual.Contains(a.IdArtista)).OrderBy(a => a.Nome).ToListAsync();
        }

        [HttpGet("Cadastrar")]
        public async Task<IActionResult> Cadastrar()
        {
            await CarregarGeneros();
            await CarregarArtista();
            return View(ViewCadastrar, new AlbumCadastroAdminViewModel());
        }


        [HttpGet("")]
        public async Task<IActionResult> Index(string? q, string? tipo, int? genero, string? ordem, string? status)
        {
            var consulta = _context.Album.Include(a => a.IdArtista).Include(a => a.IdGeneroNavigation).Include(a => a.Musica).Where(a => !a.Excluido).AsQueryable();
            int totalTodos = await consulta.CountAsync();
            int totalLancados = await consulta.CountAsync(a => a.Lancado);
            int totalInativos = await _context.Album.CountAsync(a => a.Excluido);

            if (status == "inativo")
                consulta = _context.Album.Include(a => a.IdArtista).Include(a => a.IdGeneroNavigation).Include(a => a.Musica).Where(a => a.Excluido);

            if (!string.IsNullOrWhiteSpace(q))
                consulta = consulta.Where(a => a.Nome.Contains(q) || a.IdArtista.Any(ar => ar.Nome.Contains(q)));

            if (!string.IsNullOrWhiteSpace(tipo))
                consulta = consulta.Where(a => a.Tipo == tipo);

            if (genero.HasValue)
                consulta = consulta.Where(a => a.IdGenero == genero.Value);

            if (status == "lancado")
                consulta = consulta.Where(a => a.Lancado);
            else if (status == "nao-lancado")
                consulta = consulta.Where(a => !a.Lancado);

            consulta = ordem switch
            {
                "antigos" => consulta.OrderBy(a => a.DataCadastro),
                "titulo" => consulta.OrderBy(a => a.Nome),
                "ano" => consulta.OrderByDescending(a => a.DataLancamento),
                _ => consulta.OrderByDescending(a => a.DataCadastro)

            };
            await CarregarGeneros();

            ViewBag.Busca = q;
            ViewBag.Tipo = tipo;
            ViewBag.Genero = genero;
            ViewBag.Ordem = ordem;
            ViewBag.Status = status;
            ViewBag.TotalTodos = totalTodos;
            ViewBag.TotalLancados = totalLancados;
            ViewBag.TotalNaoLancados = totalTodos - totalLancados;
            ViewBag.TotalInativos = totalInativos;



            return View(ViewLista, await consulta.ToListAsync());
        }


        [HttpPost("Cadastrar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(AlbumCadastroAdminViewModel model)
        {
            var artistas = await _context.Artista.Where(a => model.IdArtistas.Contains(a.IdArtista) && !a.Excluido).ToListAsync();
            if (artistas.Count != model.IdArtistas.Count)
                ModelState.AddModelError("IdArtistas", "Selecione artistas válidos");

            string? spotifyId = null;
            if (!string.IsNullOrWhiteSpace(model.LinkSpotify))
            {
                spotifyId = SpotifyService.ExtrairSpotifyId(model.LinkSpotify, "album");

                if (spotifyId == null)
                    ModelState.AddModelError("LinkSpotify", "Cole um link de álbum do Spotify");
                else if (await _context.Album.AnyAsync(a => a.SpotifyId == spotifyId && !a.Excluido))
                    ModelState.AddModelError("LinkSpotify", "Esse álbum já está cadastrado");
            }
            ValidarCapa(model.Capa);
            ValidarData(model.DataLancamento);

            if (!await _context.Genero.AnyAsync(g => g.IdGenero == model.IdGenero))
                ModelState.AddModelError("IdGenero", "Selecione um gênero válido");

            if (!ModelState.IsValid)
            {
                await CarregarGeneros();
                await CarregarArtista(model.IdArtistas);
                return View(ViewCadastrar, model);

            }

            // o mesmo álbum excluído antes volta a valer, com os dados novos (o SpotifyId é único no banco)
            var album = spotifyId == null ? null : await _context.Album.Include(a => a.IdArtista).FirstOrDefaultAsync(a => a.SpotifyId == spotifyId);
            if (album == null)
            {
                album = new Album();
                _context.Album.Add(album);
            }

            album.Nome = model.Nome;
            album.IdGenero = model.IdGenero!.Value;
            album.Tipo = model.Tipo;
            album.DataLancamento = model.DataLancamento;
            album.Lancado = model.Lancado;
            album.SpotifyId = spotifyId;
            album.Excluido = false;
            album.IdArtista.Clear();
            foreach (var artista in artistas)
                album.IdArtista.Add(artista);
            if (model.Capa != null)
                album.CaminhoCapa = await SalvarCapa(model.Capa);          
            else if (model.CaminhoCapa?.StartsWith("https://i.scdn.co/") == true)
                album.CaminhoCapa = model.CaminhoCapa;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Álbum cadastrado com sucesso";
            return RedirectToAction("Index");

        }
        // Mesma validação no Cadastrar e no Editar: só imagem e no máximo 5 MB
        private void ValidarCapa(IFormFile? capa)
        {
            if (capa == null) return;

            string[] extensoes = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoes.Contains(Path.GetExtension(capa.FileName).ToLower()))
                ModelState.AddModelError("Capa", "Envie uma imagem JPG, PNG ou WEBP");
            else if (capa.Length > 5 * 1024 * 1024)
                ModelState.AddModelError("Capa", "A imagem deve ter no máximo 5 MB");
        }

        private void ValidarData(DateOnly? data)
        {
            var maxima = DateOnly.FromDateTime(DateTime.Today.AddYears(1));

            if (data != null && (data.Value.Year < 1900 || data > maxima))
                ModelState.AddModelError("DataLancamento", $"Informe uma data entre 1900 e {maxima:dd/MM/yyyy}");
        }

        private IActionResult NaoEncontrado()
        {
            TempData["Erro"] = "Álbum não encontrado.";
            return RedirectToAction("Index");
        }

        private async Task<string> SalvarCapa(IFormFile capa)
        {
            var pasta = Path.Combine(_environment.WebRootPath, "images", "albuns");
            Directory.CreateDirectory(pasta);

            var nomeArquivo = Guid.NewGuid() + Path.GetExtension(capa.FileName).ToLower();

            using (var stream = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
            {
                await capa.CopyToAsync(stream);
            }

            return "/images/albuns/" + nomeArquivo;
        }

        [HttpGet("Editar/{id:int}")]
        public async Task<IActionResult> Editar(int id)
        {
            var album = await _context.Album.Include(a => a.IdArtista).Include(a => a.Musica).FirstOrDefaultAsync(a => a.IdAlbum == id && !a.Excluido);
            if (album == null)
                return NaoEncontrado();

            var model = new AlbumCadastroAdminViewModel
            {
                IdAlbum = album.IdAlbum,
                Nome = album.Nome,
                IdArtistas = album.IdArtista.Select(a => a.IdArtista).ToList(),
                IdGenero = album.IdGenero,
                Tipo = album.Tipo,
                DataLancamento = album.DataLancamento,
                LinkSpotify = album.SpotifyId != null ? "https://open.spotify.com/album/" + album.SpotifyId : null,
                Lancado = album.Lancado,
                CaminhoCapa = album.CaminhoCapa,
                Faixas = album.Musica.Where(a => !a.Excluido).OrderBy(b => b.NumeroFaixa).ToList()
            };

            await CarregarGeneros();
            await CarregarArtista(model.IdArtistas);
            return View(ViewEditar, model);
        }

        [HttpPost("Editar/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, AlbumCadastroAdminViewModel model)
        {
            // vale o id da rota (/Admin/Album/Editar/5), não o campo escondido do formulário
            model.IdAlbum = id;

            var album = await _context.Album.Include(a => a.IdArtista).Include(a => a.Musica).FirstOrDefaultAsync(a => a.IdAlbum == id && !a.Excluido);
            if (album == null)
                return NaoEncontrado();

            var artistas = await _context.Artista.Where(a => model.IdArtistas.Contains(a.IdArtista)).ToListAsync();
            if (artistas.Count != model.IdArtistas.Count)
                ModelState.AddModelError("IdArtistas", "Selecione artistas válidos");

            // igual ao Cadastrar, mas sem contar o próprio álbum na checagem de duplicado
            string? spotifyId = null;
            if (!string.IsNullOrWhiteSpace(model.LinkSpotify))
            {
                spotifyId = SpotifyService.ExtrairSpotifyId(model.LinkSpotify, "album");

                if (spotifyId == null)
                    ModelState.AddModelError("LinkSpotify", "Cole um link de álbum do Spotify");
                else if (await _context.Album.AnyAsync(a => a.SpotifyId == spotifyId && a.IdAlbum != id))
                    ModelState.AddModelError("LinkSpotify", "Esse álbum já está cadastrado");
            }

            ValidarCapa(model.Capa);
            ValidarData(model.DataLancamento);

            if (!await _context.Genero.AnyAsync(g => g.IdGenero == model.IdGenero))
                ModelState.AddModelError("IdGenero", "Selecione um gênero válido");

            if (!ModelState.IsValid)
            {
                model.CaminhoCapa = album.CaminhoCapa;
                model.Faixas = album.Musica.Where(a => !a.Excluido).OrderBy(m => m.NumeroFaixa).ToList();

                await CarregarGeneros();
                await CarregarArtista(model.IdArtistas);
                return View(ViewEditar, model);
            }
            album.Nome = model.Nome;
            album.IdGenero = model.IdGenero!.Value;
            album.Tipo = model.Tipo;
            album.DataLancamento = model.DataLancamento;
            album.Lancado = model.Lancado;
            album.SpotifyId = spotifyId;   // link apagado = álbum sem Spotify

            // capa: só troca se veio arquivo novo ou outra capa do Spotify; senão mantém a atual
            if (model.Capa != null)
                album.CaminhoCapa = await SalvarCapa(model.Capa);
            else if (model.CaminhoCapa?.StartsWith("https://i.scdn.co/") == true)
                album.CaminhoCapa = model.CaminhoCapa;

            album.IdArtista.Clear();
            foreach (var artista in artistas)
            {
                artista.Excluido = false;
                album.IdArtista.Add(artista);
            }

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Álbum atualizado com sucesso";
            return RedirectToAction("Index");
        }

        [HttpPost("Excluir/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var album = await _context.Album.FirstOrDefaultAsync(a => a.IdAlbum == id && !a.Excluido);
            if (album == null)
                return NaoEncontrado();

            album.Excluido = true;
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Álbum excluído com sucesso";
            return RedirectToAction("Index");
        }

        // Volta o álbum para o site junto com os artistas dele que estavam inativos
        [HttpPost("Reativar/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reativar(int id)
        {
            var album = await _context.Album.Include(a => a.IdArtista).FirstOrDefaultAsync(a => a.IdAlbum == id && a.Excluido);
            if (album == null)
                return NaoEncontrado();

            album.Excluido = false;
            foreach (var artista in album.IdArtista)
                artista.Excluido = false;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = $"Álbum {album.Nome} reativado com sucesso";
            return RedirectToAction("Index", new { status = "inativo" });
        }



    }
}