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

    [StringLength(30, ErrorMessage = "O ID do Spotify deve ter no máximo 30 caracteres.")]
    public string? SpotifyId { get; set; }

    [RegularExpression("^(ativo|inativo)$", ErrorMessage = "Status inválido.")]
    public string Status { get; set; } = "ativo";

    public bool EhEdicao => IdArtista > 0;
}