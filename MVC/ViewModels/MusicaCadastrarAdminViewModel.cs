using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

/// <summary>Dados do formulário de cadastro e edição de música (admin).</summary>
public class MusicaCadastrarAdminViewModel
{
    // Só usado no Editar (fica 0 no Cadastrar)
    public int IdMusica { get; set; }

    [Required(ErrorMessage = "Informe o título da música.")]
    [StringLength(120, ErrorMessage = "O título deve ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // O artista vem pelo álbum (Musica -> Album -> Artista), então o form só escolhe o álbum.
    [Required(ErrorMessage = "Selecione o álbum.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um álbum válido.")]
    public int? IdAlbum { get; set; }

    [Required(ErrorMessage = "Informe o número da faixa.")]
    [Range(1, 999, ErrorMessage = "O número da faixa deve ser maior que zero.")]
    public int? NumeroFaixa { get; set; }

    // Digitada como mm:ss; o controller converte para segundos (Musica.Duracao).
    [Required(ErrorMessage = "Informe a duração.")]
    [RegularExpression(@"^\d{1,2}:[0-5]\d$", ErrorMessage = "Use o formato mm:ss (ex.: 3:45).")]
    public string Duracao { get; set; } = string.Empty;

    public bool Explicito { get; set; }

    // "spotify" ou "arquivo": a música tem SpotifyId OU CaminhoAudio, nunca os dois (CK_Musica_Fonte)
    public string Fonte { get; set; } = "spotify";

    // Link (open.spotify.com/track/ID?si=...), URI (spotify:track:ID) ou ID puro.
    // O controller recorta o ID com ExtrairSpotifyId (MusicaController).
    [StringLength(255, ErrorMessage = "O link do Spotify deve ter no máximo 255 caracteres.")]
    public string? LinkSpotify { get; set; }

    // Arquivo de áudio enviado pelo admin (mesma ideia do IFormFile Foto do BiblioTec).
    // O controller salva em wwwroot e grava o caminho em Musica.CaminhoAudio.
    public IFormFile? Audio { get; set; }

    // Áudio atual, só para mostrar na tela do Editar
    public string? CaminhoAudio { get; set; }
}
