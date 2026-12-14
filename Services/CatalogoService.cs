using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;
using MusicHub.ViewModels;

namespace MusicHub.Services;

// É ESSA a classe que as telas usam para mostrar o catálogo (Home, listas, artista, álbum e busca).
// Ela lê SÓ do banco: nenhuma tela chama o Spotify, então o site nunca gasta a cota da API.
// O Spotify entra só em dois lugares:
//   - no admin, em "Importar do Spotify", que grava artista, álbum e músicas no banco (ImportarAdminController);
//   - no player, que toca pelo SpotifyId salvo no banco (wwwroot/js/player.js), sem usar a nossa cota.
//
// Para usar numa controller: coloque CatalogoService no construtor, igual se faz com o AppDbContext.
public class CatalogoService
{
    // collation do SQL Server que ignora maiúsculas e acentos: "musica" acha "Música"
    private const string SemAcento = "Latin1_General_CI_AI";

    private readonly AppDbContext _context;

    public CatalogoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Artista>> ListarArtistasAsync(int? genero)
    {
        var query = _context.Artista.AsNoTracking().Where(a => !a.Excluido);

        if (genero != null)
            query = query.Where(a => a.IdAlbum.Any(ab => ab.IdGenero == genero && !ab.Excluido));

        return await query.OrderBy(a => a.Nome).ToListAsync();
    }

    public async Task<ArtistaViewModel?> ObterArtistaAsync(int id)
    {
        var model = await _context.Artista
            .AsNoTracking()
            .Where(a => a.IdArtista == id && !a.Excluido)
            .Select(a => new ArtistaViewModel { Artist = a, Foto = a.CaminhoFoto, Followers = a.IdUsuario.Count })
            .FirstOrDefaultAsync();

        if (model == null) return null;

        model.Albums = await Albuns()
            .Where(a => a.IdArtista.Any(ar => ar.IdArtista == id))
            .OrderByDescending(a => a.DataLancamento)
            .ToListAsync();

        // as 5 mais curtidas do artista (empate: a ordem das faixas)
        model.TopTracks = await Musicas()
            .Where(m => m.IdAlbumNavigation.IdArtista.Any(ar => ar.IdArtista == id))
            .OrderByDescending(m => m.IdUsuario.Count)
            .ThenBy(m => m.NumeroFaixa)
            .Take(5)
            .ToListAsync();

        return model;
    }

    public async Task<List<Album>> ListarAlbunsAsync(int? genero)
    {
        var query = Albuns();

        if (genero != null)
            query = query.Where(a => a.IdGenero == genero);

        return await query.OrderByDescending(a => a.DataLancamento).ToListAsync();
    }

    // Para a tela do álbum (do Diogo): já vem com os artistas e as músicas na ordem das faixas
    public async Task<Album?> ObterAlbumAsync(int id)
    {
        return await _context.Album
            .AsNoTracking()
            .Include(a => a.IdArtista.Where(ar => !ar.Excluido))
            .Include(a => a.Musica.Where(m => !m.Excluido).OrderBy(m => m.NumeroFaixa))
            .FirstOrDefaultAsync(a => a.IdAlbum == id && !a.Excluido);
    }

    // Tela do álbum, "Mais de [artista]": outros álbuns de qualquer um dos artistas deste, mais novos primeiro
    public async Task<List<Album>> MaisDoArtistaAsync(Album album, int quantidade)
    {
        var artistas = album.IdArtista.Select(a => a.IdArtista).ToList();

        return await Albuns()
            .Where(a => a.IdAlbum != album.IdAlbum && a.IdArtista.Any(ar => artistas.Contains(ar.IdArtista)))
            .OrderByDescending(a => a.DataLancamento)
            .Take(quantidade)
            .ToListAsync();
    }

    // Tela do álbum, "Relacionados": mesmo gênero, de outros artistas (os do artista já estão no "Mais de"), mais curtidos primeiro
    public async Task<List<Album>> RelacionadosAsync(Album album, int quantidade)
    {
        var artistas = album.IdArtista.Select(a => a.IdArtista).ToList();

        return await Albuns()
            .Where(a => a.IdGenero == album.IdGenero && !a.IdArtista.Any(ar => artistas.Contains(ar.IdArtista)))
            .OrderByDescending(a => a.IdUsuario.Count)
            .ThenByDescending(a => a.DataLancamento)
            .Take(quantidade)
            .ToListAsync();
    }

    // Busca pelo nome da música, do álbum ou do artista, sem diferenciar acentos. quantidade: 10, 20, 30... (botão "Mostrar mais")
    public async Task<List<Musica>> BuscarMusicasAsync(string busca, int quantidade = 10)
    {
        return await Musicas()
            .Where(m => EF.Functions.Collate(m.Nome, SemAcento).Contains(busca)
                || EF.Functions.Collate(m.IdAlbumNavigation.Nome, SemAcento).Contains(busca)
                || m.IdAlbumNavigation.IdArtista.Any(a => !a.Excluido && EF.Functions.Collate(a.Nome, SemAcento).Contains(busca)))
            .OrderByDescending(m => m.IdUsuario.Count)
            .ThenBy(m => m.Nome)
            .Take(quantidade)
            .ToListAsync();
    }

    // Busca global: artistas e álbuns pelo nome, sem diferenciar acentos (mesma regra da busca de músicas)
    public async Task<List<Artista>> BuscarArtistasAsync(string busca, int quantidade)
    {
        return await _context.Artista
            .AsNoTracking()
            .Where(a => !a.Excluido && EF.Functions.Collate(a.Nome, SemAcento).Contains(busca))
            .OrderByDescending(a => a.IdUsuario.Count)
            .ThenBy(a => a.Nome)
            .Take(quantidade)
            .ToListAsync();
    }

    public async Task<List<Album>> BuscarAlbunsAsync(string busca, int quantidade)
    {
        return await Albuns()
            .Where(a => EF.Functions.Collate(a.Nome, SemAcento).Contains(busca))
            .OrderByDescending(a => a.IdUsuario.Count)
            .ThenBy(a => a.Nome)
            .Take(quantidade)
            .ToListAsync();
    }

    // Minhas playlists: os álbuns que o usuário salvou (tabela FavoritoAlbum, gravada pelo botão "Salvar" do álbum)
    public async Task<List<Album>> AlbunsSalvosAsync(int idUsuario)
    {
        return await Albuns()
            .Where(a => a.IdUsuario.Any(u => u.IdUsuario == idUsuario))
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    // Home: as músicas mais curtidas no MusicHub (empate: as cadastradas por último)
    public async Task<List<Musica>> MaisCurtidasAsync(int quantidade)
    {
        return await Musicas()
            .OrderByDescending(m => m.IdUsuario.Count)
            .ThenByDescending(m => m.DataCadastro)
            .Take(quantidade)
            .ToListAsync();
    }

    // Home: os álbuns mais curtidos (empate: os cadastrados por último)
    public async Task<List<Album>> AlbunsEmAltaAsync(int quantidade)
    {
        return await Albuns()
            .OrderByDescending(a => a.IdUsuario.Count)
            .ThenByDescending(a => a.DataCadastro)
            .Take(quantidade)
            .ToListAsync();
    }

    // Álbuns que podem aparecer no site: lançados, não excluídos, já com os artistas ativos (para NomesArtistas)
    private IQueryable<Album> Albuns() => _context.Album
        .AsNoTracking()
        .Include(a => a.IdArtista.Where(ar => !ar.Excluido))
        .Where(a => a.Lancado && !a.Excluido);

    // Músicas que podem aparecer no site: não excluídas e de um álbum que aparece no site
    private IQueryable<Musica> Musicas() => _context.Musica
        .AsNoTracking()
        .Include(m => m.IdAlbumNavigation)
        .ThenInclude(a => a.IdArtista.Where(ar => !ar.Excluido))
        .Where(m => !m.Excluido && m.IdAlbumNavigation.Lancado && !m.IdAlbumNavigation.Excluido);
}
