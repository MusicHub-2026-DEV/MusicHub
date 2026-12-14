using MusicHub.Models;

namespace MusicHub.ViewModels;

public class ArtistasViewModel
{
    public List<Artista> Artistas { get; set; } = new();

    // usados para montar os botões de filtro
    public List<Genero> Generos { get; set; } = new();

    // gênero clicado (null = "Todos")
    public int? GeneroSelecionado { get; set; }
}
