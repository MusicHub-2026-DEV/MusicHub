using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.Services;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

// Minhas playlists e a tela de uma playlist. Só entra quem está logado ([Authorize] manda pro login).
// Criar e Editar são do Diogo: é só adicionar as actions aqui embaixo.
[Authorize]
public class PlaylistController : Controller
{
    // capa da playlist: mesmos formatos aceitos na foto do usuário (LoginController) e no máximo 5 MB
    private static readonly string[] ExtensoesCapa = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long TamanhoMaxCapa = 5 * 1024 * 1024;

    private readonly AppDbContext _context;
    private readonly CatalogoService _catalogo;
    private readonly IWebHostEnvironment _env;
    private readonly MusicasCurtidasService _curtidas;

    public PlaylistController(AppDbContext context, CatalogoService catalogo, IWebHostEnvironment env, MusicasCurtidasService curtidas)
    {
        _context = context;
        _catalogo = catalogo;
        _env = env;
        _curtidas = curtidas;
    }

    // o id do usuário logado foi guardado no login (ClaimTypes.NameIdentifier, na LoginController)
    private int IdUsuarioLogado => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET /Playlist → as playlists do usuário logado ("Músicas Curtidas" sempre primeiro, depois as mais novas)
    // e, abaixo delas, os álbuns que ele salvou pelo botão "Salvar" da tela do álbum
    public async Task<IActionResult> Index()
    {
        // quem criou a conta antes das "Músicas Curtidas" existirem ganha a playlist aqui
        var curtidas = await _curtidas.ObterPlaylistAsync(IdUsuarioLogado);

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Include(p => p.PlaylistMusica.Where(pm => !pm.IdMusicaNavigation.Excluido && pm.IdMusicaNavigation.IdAlbumNavigation.Lancado && !pm.IdMusicaNavigation.IdAlbumNavigation.Excluido))
            .ThenInclude(pm => pm.IdMusicaNavigation)
            // álbum e artistas: o ▶ do card toca a playlist ali mesmo e precisa da capa e do nome do artista de cada faixa
            .ThenInclude(m => m.IdAlbumNavigation)
            .ThenInclude(a => a.IdArtista)
            .Where(p => p.IdUsuario == IdUsuarioLogado && !p.Excluido)
            .OrderByDescending(p => p.IdPlaylist == curtidas.IdPlaylist)
            .ThenByDescending(p => p.DataCriacao)
            .ToListAsync();

        ViewData["IdCurtidas"] = curtidas.IdPlaylist;
        ViewData["AlbunsSalvos"] = await _catalogo.AlbunsSalvosAsync(IdUsuarioLogado);

        return View(playlists);
    }

    // GET /Playlist/Detalhes/5 → o dono vê sempre; os outros só se a playlist for pública
    public async Task<IActionResult> Detalhes(int id)
    {
        var playlist = await _context.Playlist
            .AsNoTracking()
            .Include(p => p.IdUsuario1)
            .Include(p => p.PlaylistMusica.Where(pm => !pm.IdMusicaNavigation.Excluido && pm.IdMusicaNavigation.IdAlbumNavigation.Lancado && !pm.IdMusicaNavigation.IdAlbumNavigation.Excluido))
            .ThenInclude(pm => pm.IdMusicaNavigation)
            .ThenInclude(m => m.IdAlbumNavigation)
            .ThenInclude(a => a.IdArtista.Where(ar => !ar.Excluido))
            .FirstOrDefaultAsync(p => p.IdPlaylist == id && !p.Excluido && (p.Publico || p.IdUsuario == IdUsuarioLogado));

        if (playlist == null) return NotFound();

        return View(playlist);
    }

    // GET /Playlist/Criar → tela de nova playlist (as músicas são buscadas pelo JS em BuscarMusicas).
    // Vindo do "Criar playlist" da tela do álbum (?album=5), já começa com o nome e as músicas do álbum.
    [HttpGet]
    public async Task<IActionResult> Criar(int? album)
    {
        var model = new CriarPlaylistViewModel();

        if (album != null)
        {
            var dados = await _context.Album
                .AsNoTracking()
                .Where(a => a.IdAlbum == album && a.Lancado && !a.Excluido)
                .Select(a => new { a.Nome, Musicas = a.Musica.OrderBy(m => m.NumeroFaixa).Select(m => m.IdMusica).ToList() })
                .FirstOrDefaultAsync();

            if (dados != null)
            {
                model.Nome = dados.Nome.Length > 60 ? dados.Nome[..60] : dados.Nome;
                model.MusicasSelecionadas = await MusicasPorIdAsync(dados.Musicas);
            }
        }

        return View(model);
    }

    // POST /Playlist/Criar → o formulário vem em multipart/form-data por causa da capa
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(CriarPlaylistViewModel model)
    {
        ValidarFormulario(model);

        // só entram músicas que existem e aparecem no site; ids repetidos ou inventados são ignorados
        var musicas = await MusicasPorIdAsync(model.Musicas);

        if (!ModelState.IsValid)
        {
            // o navegador não deixa devolver o arquivo da capa, então o usuário escolhe de novo
            model.MusicasSelecionadas = musicas;
            return View(model);
        }

        var playlist = new Playlist
        {
            IdUsuario = IdUsuarioLogado,
            Nome = model.Nome,
            Descricao = model.Descricao,
            Publico = model.Publico,
        };

        // sem capa, CaminhoFoto fica nulo e as telas mostram a capa padrão (nota musical branca no fundo roxo)
        if (model.Capa != null)
        {
            playlist.CaminhoFoto = await SalvarCapaAsync(model.Capa);
        }

        // A tela da playlist ordena pela DataAdicao, que no banco só guarda segundos (DATETIME2(0)).
        // Somando 1 segundo por música, a ordem em que o usuário adicionou fica guardada.
        var agora = DateTime.Now;
        for (var i = 0; i < musicas.Count; i++)
        {
            playlist.PlaylistMusica.Add(new PlaylistMusica { IdMusica = musicas[i].Id, DataAdicao = agora.AddSeconds(i) });
        }

        _context.Playlist.Add(playlist);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Detalhes), new { id = playlist.IdPlaylist });
    }

    // GET /Playlist/Editar/5 → mesma tela do Criar, já preenchida (só o dono; as músicas são mexidas na tela da playlist)
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var playlist = await MinhaPlaylistAsync(id);

        if (playlist == null) return NotFound();

        // "Músicas Curtidas" não pode ser renomeada: é pelo nome que ela é achada
        if (MusicasCurtidasService.EhCurtidas(playlist)) return BadRequest();

        var model = new CriarPlaylistViewModel
        {
            IdPlaylist = playlist.IdPlaylist,
            Nome = playlist.Nome,
            Descricao = playlist.Descricao,
            Publico = playlist.Publico,
            CaminhoFoto = playlist.CaminhoFoto,
        };

        return View(nameof(Criar), model);
    }

    // POST /Playlist/Editar/5 → sem arquivo novo, a capa atual continua
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, CriarPlaylistViewModel model)
    {
        var playlist = await MinhaPlaylistAsync(id);

        if (playlist == null) return NotFound();

        if (MusicasCurtidasService.EhCurtidas(playlist)) return BadRequest();

        ValidarFormulario(model);

        if (!ModelState.IsValid)
        {
            model.IdPlaylist = id;
            model.CaminhoFoto = playlist.CaminhoFoto;
            return View(nameof(Criar), model);
        }

        playlist.Nome = model.Nome;
        playlist.Descricao = model.Descricao;
        playlist.Publico = model.Publico;

        string? antiga = null;
        if (model.Capa != null)
        {
            antiga = playlist.CaminhoFoto;
            playlist.CaminhoFoto = await SalvarCapaAsync(model.Capa);
        }

        await _context.SaveChangesAsync();

        ApagarCapaAntiga(antiga);

        TempData["Sucesso"] = "Playlist atualizada.";
        return RedirectToAction(nameof(Detalhes), new { id });
    }

    // Validação comum do Criar e do Editar: nome, descrição e capa
    private void ValidarFormulario(CriarPlaylistViewModel model)
    {
        model.Nome = model.Nome?.Trim() ?? string.Empty;
        model.Descricao = string.IsNullOrWhiteSpace(model.Descricao) ? null : model.Descricao.Trim();

        // espaços em branco passam no [Required] do model binding, então confere de novo depois do Trim
        if (model.Nome.Length == 0)
        {
            ModelState.AddModelError(nameof(model.Nome), "Dê um nome para a sua playlist.");
        }
        else if (MusicasCurtidasService.EhNomeReservado(model.Nome))
        {
            // a playlist padrão já existe em toda conta; outra com o mesmo nome confundiria o "curtir"
            ModelState.AddModelError(nameof(model.Nome), $"\"{MusicasCurtidasService.NomePlaylist}\" é uma playlist que já existe na sua conta. Escolha outro nome.");
        }

        if (model.Capa != null)
        {
            var erroCapa = ValidarCapa(model.Capa);
            if (erroCapa != null) ModelState.AddModelError(nameof(model.Capa), erroCapa);
        }
    }

    // POST /Playlist/AlterarFoto/5 → o dono troca a capa pela tela de detalhes (campo "capa" do formulário)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarFoto(int id, IFormFile? capa)
    {
        var playlist = await MinhaPlaylistAsync(id);

        if (playlist == null) return NotFound();

        if (capa == null || capa.Length == 0)
        {
            TempData["ErroCapa"] = "Escolha uma imagem PNG, JPG ou WEBP.";
            return RedirectToAction(nameof(Detalhes), new { id });
        }

        var erro = ValidarCapa(capa);

        if (erro != null)
        {
            TempData["ErroCapa"] = erro;
            return RedirectToAction(nameof(Detalhes), new { id });
        }

        var antiga = playlist.CaminhoFoto;
        playlist.CaminhoFoto = await SalvarCapaAsync(capa);
        await _context.SaveChangesAsync();

        ApagarCapaAntiga(antiga);

        return RedirectToAction(nameof(Detalhes), new { id });
    }

    // Confere formato e tamanho da capa; devolve a mensagem de erro ou null se estiver tudo certo
    private static string? ValidarCapa(IFormFile capa)
    {
        var extensao = Path.GetExtension(capa.FileName).ToLowerInvariant();

        if (!ExtensoesCapa.Contains(extensao) || !capa.ContentType.StartsWith("image/"))
            return "Use uma imagem PNG, JPG ou WEBP.";

        if (capa.Length > TamanhoMaxCapa)
            return "A imagem deve ter no máximo 5 MB.";

        return null;
    }

    // Grava a capa em wwwroot/images/playlists e devolve o caminho para guardar em Playlist.CaminhoFoto
    private async Task<string> SalvarCapaAsync(IFormFile capa)
    {
        var pasta = Path.Combine(_env.WebRootPath, "images", "playlists");
        Directory.CreateDirectory(pasta);

        // nome aleatório: nunca usa o nome que veio do usuário no caminho do arquivo
        var nomeArquivo = Guid.NewGuid() + Path.GetExtension(capa.FileName).ToLowerInvariant();

        using (var stream = new FileStream(Path.Combine(pasta, nomeArquivo), FileMode.Create))
        {
            await capa.CopyToAsync(stream);
        }

        return "/images/playlists/" + nomeArquivo;
    }

    // Ao trocar a foto, o arquivo antigo não serve mais. Só apaga o que está na nossa pasta de capas
    private void ApagarCapaAntiga(string? caminho)
    {
        const string prefixo = "/images/playlists/";

        if (caminho == null || !caminho.StartsWith(prefixo)) return;

        var arquivo = Path.Combine(_env.WebRootPath, "images", "playlists", Path.GetFileName(caminho));

        if (System.IO.File.Exists(arquivo)) System.IO.File.Delete(arquivo);
    }

    // GET /Playlist/BuscarMusicas?q=... → JSON usado pela lista "Adicionar músicas" do Criar.
    // Sem texto: as mais curtidas, pra tela não começar vazia.
    [HttpGet]
    public async Task<IActionResult> BuscarMusicas(string? q)
    {
        q = q?.Trim();

        var musicas = string.IsNullOrEmpty(q)
            ? await _catalogo.MaisCurtidasAsync(20)
            : await _catalogo.BuscarMusicasAsync(q, 20);

        return Json(musicas.Select(ParaResumo));
    }

    // Busca as músicas pelos ids, sem repetir e na mesma ordem dos ids.
    // Mesmo filtro do CatalogoService: música e álbum não excluídos e álbum já lançado.
    private async Task<List<MusicaResumo>> MusicasPorIdAsync(List<int> ids)
    {
        ids = ids.Distinct().ToList();
        if (ids.Count == 0) return new List<MusicaResumo>();

        var encontradas = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdAlbumNavigation)
            .ThenInclude(a => a.IdArtista)
            .Where(m => ids.Contains(m.IdMusica) && !m.Excluido && m.IdAlbumNavigation.Lancado && !m.IdAlbumNavigation.Excluido)
            .ToListAsync();

        return ids
            .Select(id => encontradas.FirstOrDefault(m => m.IdMusica == id))
            .Where(m => m != null)
            .Select(m => ParaResumo(m!))
            .ToList();
    }

    private static MusicaResumo ParaResumo(Musica m) => new()
    {
        Id = m.IdMusica,
        Nome = m.Nome,
        Artistas = m.IdAlbumNavigation.NomesArtistas,
        Capa = m.IdAlbumNavigation.CaminhoCapa,
        Duracao = m.Duracao,
        Explicito = m.Explicito,
    };

    // POST /Playlist/Excluir/5 → não apaga do banco, só marca como excluída (igual artista e usuário)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var playlist = await MinhaPlaylistAsync(id);

        if (playlist == null) return NotFound();

        // "Músicas Curtidas" é a playlist padrão da conta: não dá para excluir
        if (MusicasCurtidasService.EhCurtidas(playlist)) return BadRequest();

        playlist.Excluido = true;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // POST /Playlist/AdicionarMusica → vem do botão "+" da busca (aberta pelo "Adicionar músicas" da playlist)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica(int idPlaylist, int idMusica, string? q, int quantidade = 10)
    {
        var playlist = await MinhaPlaylistAsync(idPlaylist);

        if (playlist == null) return NotFound();

        // adicionar em "Músicas Curtidas" é o mesmo que curtir a música
        if (MusicasCurtidasService.EhCurtidas(playlist))
        {
            await _curtidas.CurtirAsync(IdUsuarioLogado, idMusica);
            return RedirectToAction("Index", "Busca", new { q, quantidade, playlist = idPlaylist });
        }

        var musicaExiste = await _context.Musica.AnyAsync(m => m.IdMusica == idMusica && !m.Excluido && m.IdAlbumNavigation.Lancado && !m.IdAlbumNavigation.Excluido);
        var jaEstaNaPlaylist = await _context.PlaylistMusica.AnyAsync(pm => pm.IdPlaylist == idPlaylist && pm.IdMusica == idMusica);

        if (musicaExiste && !jaEstaNaPlaylist)
        {
            _context.PlaylistMusica.Add(new PlaylistMusica { IdPlaylist = idPlaylist, IdMusica = idMusica });
            await _context.SaveChangesAsync();
        }

        // volta pra mesma busca, pra dar pra adicionar várias seguidas
        return RedirectToAction("Index", "Busca", new { q, quantidade, playlist = idPlaylist });
    }

    // POST /Playlist/RemoverMusica
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverMusica(int idPlaylist, int idMusica)
    {
        var playlist = await MinhaPlaylistAsync(idPlaylist);

        if (playlist == null) return NotFound();

        // tirar de "Músicas Curtidas" é o mesmo que descurtir a música
        if (MusicasCurtidasService.EhCurtidas(playlist))
        {
            await _curtidas.DescurtirAsync(IdUsuarioLogado, idMusica);
            return RedirectToAction(nameof(Detalhes), new { id = idPlaylist });
        }

        var item = await _context.PlaylistMusica.FirstOrDefaultAsync(pm => pm.IdPlaylist == idPlaylist && pm.IdMusica == idMusica);

        if (item != null)
        {
            _context.PlaylistMusica.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Detalhes), new { id = idPlaylist });
    }

    // GET /Playlist/Curtidas → JSON com os ids das músicas curtidas; o player usa para mostrar "+" ou "✓"
    [HttpGet]
    public async Task<IActionResult> Curtidas()
    {
        return Json(await _curtidas.IdsCurtidosAsync(IdUsuarioLogado));
    }

    // POST /Playlist/Curtir → o "+" do player: curte ou descurte e devolve { curtida: true/false }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Curtir(int idMusica)
    {
        var curtida = await _curtidas.AlternarAsync(IdUsuarioLogado, idMusica);

        if (curtida == null) return NotFound();

        return Json(new { curtida });
    }

    // Só devolve a playlist se ela for do usuário logado: é isso que impede alguém de mexer
    // na playlist de outra pessoa trocando o id na URL ou no formulário
    private Task<Playlist?> MinhaPlaylistAsync(int id)
    {
        return _context.Playlist.FirstOrDefaultAsync(p => p.IdPlaylist == id && p.IdUsuario == IdUsuarioLogado && !p.Excluido);
    }
}
