using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.Models;

namespace MusicHub.Services;

// Músicas curtidas do usuário.
// Curtir uma música faz duas coisas juntas, para uma não ficar diferente da outra:
//   1. grava em FavoritoMusica (é o que o "Top 10 mais curtidas" da Home conta);
//   2. põe a música na playlist padrão "Músicas Curtidas" do usuário.
// Essa playlist é criada no cadastro (LoginController) e não pode ser excluída, editada nem recriada
// pelo usuário. Ela é achada pelo nome, então não precisa de coluna nova no banco.
public class MusicasCurtidasService
{
    public const string NomePlaylist = "Músicas Curtidas";
    public const string DescricaoPlaylist = "Todas as músicas que você curtiu.";

    private readonly AppDbContext _context;

    public MusicasCurtidasService(AppDbContext context)
    {
        _context = context;
    }

    // true se esta é a playlist padrão de curtidas (pelo nome, sem diferenciar maiúsculas)
    public static bool EhCurtidas(Playlist playlist) => EhNomeReservado(playlist.Nome);

    // usado para barrar quem tenta criar outra playlist com este nome
    public static bool EhNomeReservado(string? nome) =>
        string.Equals(nome?.Trim(), NomePlaylist, StringComparison.OrdinalIgnoreCase);

    // Cria a playlist para o cadastro novo, sem salvar (quem chama salva junto com o usuário)
    public static Playlist NovaPlaylist() => new()
    {
        Nome = NomePlaylist,
        Descricao = DescricaoPlaylist,
        Publico = false,
    };

    // A playlist do usuário. Quem já tinha conta antes desta função não a tem: ela é criada na primeira vez que for preciso.
    public async Task<Playlist> ObterPlaylistAsync(int idUsuario)
    {
        var playlist = await _context.Playlist
            .FirstOrDefaultAsync(p => p.IdUsuario == idUsuario && p.Nome == NomePlaylist && !p.Excluido);

        if (playlist != null) return playlist;

        playlist = NovaPlaylist();
        playlist.IdUsuario = idUsuario;
        _context.Playlist.Add(playlist);
        await _context.SaveChangesAsync();

        return playlist;
    }

    // ids das músicas que o usuário curtiu (o player usa para mostrar "+" ou "✓")
    public Task<List<int>> IdsCurtidosAsync(int idUsuario)
    {
        return _context.Usuario
            .AsNoTracking()
            .Where(u => u.IdUsuario == idUsuario)
            .SelectMany(u => u.IdMusica)
            .Select(m => m.IdMusica)
            .ToListAsync();
    }

    // Curtiu → descurta; não curtiu → curta. Devolve se a música ficou curtida, ou null se ela não existe.
    public async Task<bool?> AlternarAsync(int idUsuario, int idMusica)
    {
        var jaCurtiu = await _context.Usuario
            .Where(u => u.IdUsuario == idUsuario)
            .SelectMany(u => u.IdMusica)
            .AnyAsync(m => m.IdMusica == idMusica);

        if (jaCurtiu)
        {
            await DescurtirAsync(idUsuario, idMusica);
            return false;
        }

        return await CurtirAsync(idUsuario, idMusica) ? true : null;
    }

    // false se a música não existe (ou foi excluída)
    public async Task<bool> CurtirAsync(int idUsuario, int idMusica)
    {
        var musica = await _context.Musica.FirstOrDefaultAsync(m => m.IdMusica == idMusica && !m.Excluido);
        if (musica == null) return false;

        var playlist = await ObterPlaylistAsync(idUsuario);

        var usuario = await _context.Usuario
            .Include(u => u.IdMusica.Where(m => m.IdMusica == idMusica))
            .FirstAsync(u => u.IdUsuario == idUsuario);

        if (usuario.IdMusica.Count == 0) usuario.IdMusica.Add(musica);

        var estaNaPlaylist = await _context.PlaylistMusica
            .AnyAsync(pm => pm.IdPlaylist == playlist.IdPlaylist && pm.IdMusica == idMusica);

        if (!estaNaPlaylist)
        {
            _context.PlaylistMusica.Add(new PlaylistMusica { IdPlaylist = playlist.IdPlaylist, IdMusica = idMusica });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task DescurtirAsync(int idUsuario, int idMusica)
    {
        var playlist = await ObterPlaylistAsync(idUsuario);

        var usuario = await _context.Usuario
            .Include(u => u.IdMusica.Where(m => m.IdMusica == idMusica))
            .FirstAsync(u => u.IdUsuario == idUsuario);

        foreach (var musica in usuario.IdMusica.ToList())
        {
            usuario.IdMusica.Remove(musica);
        }

        var item = await _context.PlaylistMusica
            .FirstOrDefaultAsync(pm => pm.IdPlaylist == playlist.IdPlaylist && pm.IdMusica == idMusica);

        if (item != null) _context.PlaylistMusica.Remove(item);

        await _context.SaveChangesAsync();
    }
}
