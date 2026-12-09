using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

/// <summary>Dados do formulário de cadastro de música (admin).</summary>
public class MusicaCadastrarAdminViewModel
{
    [Required(ErrorMessage = "Informe o título da música.")]
    [StringLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // O artista vem pelo álbum (Musica -> Album -> Artista), então o form só escolhe o álbum.
    [Required(ErrorMessage = "Selecione o álbum.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um álbum válido.")]
    public int? IdAlbum { get; set; }

    [Required(ErrorMessage = "Informe o número da faixa.")]
    [Range(1, 999, ErrorMessage = "O número da faixa deve ser maior que zero.")]
    public int? NumeroFaixa { get; set; }

    // TODO(human): definir a propriedade de duração da música

    public bool Explicito { get; set; }

    [StringLength(30, ErrorMessage = "O ID do Spotify deve ter no máximo 30 caracteres.")]
    public string? SpotifyId { get; set; }

    // Arquivo de áudio enviado pelo admin (mesma ideia do IFormFile Foto do BiblioTec).
    // O controller salva em wwwroot e grava o caminho em Musica.CaminhoAudio.
    public IFormFile? Audio { get; set; }
}
