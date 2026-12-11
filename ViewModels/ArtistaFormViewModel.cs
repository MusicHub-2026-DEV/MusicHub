using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

/// <summary>Dados do formulário de cadastro/edição de artista (admin).</summary>
public class ArtistaFormViewModel
{
    public int IdArtista { get; set; }

    [Required(ErrorMessage = "Informe o nome do artista.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "A biografia deve ter no máximo 1000 caracteres.")]
    public string? Biografia { get; set; }

    // Link (open.spotify.com/artist/ID?si=...), URI (spotify:artist:ID) ou ID puro.
    // O controller recorta o ID (mesma ideia do LinkSpotify da Música) — não gasta cota do Spotify.
    [StringLength(255, ErrorMessage = "O link do Spotify deve ter no máximo 255 caracteres.")]
    public string? LinkSpotify { get; set; }

    // Foto enviada pelo admin; o controller salva em wwwroot/images/artista e grava em Artista.CaminhoFoto
    public IFormFile? Foto { get; set; }

    // Foto atual, só para mostrar na tela do Editar
    public string? CaminhoFoto { get; set; }

    [RegularExpression("^(ativo|inativo)$", ErrorMessage = "Status inválido.")]
    public string Status { get; set; } = "ativo";

    public bool EhEdicao => IdArtista > 0;
}
