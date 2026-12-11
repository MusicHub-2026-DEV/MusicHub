using System.ComponentModel.DataAnnotations;
using MusicHub.Models;

namespace MusicHub.ViewModels;

public class AlbumCadastroAdminViewModel
{
    public int IdAlbum { get; set; }

    [Required(ErrorMessage = "Informe o título do álbum.")]
    [StringLength(120, ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [MinLength(1, ErrorMessage = "Selecione pelo menos um artista.")]
    public List<int> IdArtistas { get; set; } = new();

    [Required(ErrorMessage = "Selecione o gênero.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um gênero válido.")]
    public int? IdGenero { get; set; }

    [Required(ErrorMessage = "Selecione o tipo.")]
    [RegularExpression("^(Album|Single)$", ErrorMessage = "Escolha Álbum ou Single.")]
    public string Tipo { get; set; } = "Album";

    public DateOnly? DataLancamento { get; set; }

    
    [StringLength(255, ErrorMessage = "O link do Spotify deve ter no máximo 255 caracteres.")]
    public string? LinkSpotify { get; set; }

    public bool Lancado { get; set; } = true;

    public IFormFile? Capa { get; set; }

    public string? CaminhoCapa { get; set; }

    public List<Musica> Faixas { get; set; } = new();
}
