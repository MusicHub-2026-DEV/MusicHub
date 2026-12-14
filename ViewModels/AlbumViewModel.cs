using MusicHub.Models;

namespace MusicHub.ViewModels;

// Tela de um álbum (AlbumController.Index)
public class AlbumViewModel
{
    // já vem com os artistas e as músicas na ordem das faixas (CatalogoService.ObterAlbumAsync)
    public Album Album { get; set; } = null!;

    public List<Album> MaisDoArtista { get; set; } = new();

    public List<Album> Relacionados { get; set; } = new();

    // o usuário logado já salvou este álbum (tabela FavoritoAlbum)? Sem login é sempre false
    public bool Salvo { get; set; }
}
