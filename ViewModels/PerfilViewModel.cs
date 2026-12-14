using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

// Tela "Meu perfil": o usuário troca o nome e a foto
public class PerfilViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(50, ErrorMessage = "O nome pode ter no máximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    // foto nova (opcional): sem arquivo, a foto atual continua
    public IFormFile? Foto { get; set; }

    // só para mostrar: e-mail e foto atual vêm do banco, nunca do formulário
    public string Email { get; set; } = string.Empty;
    public string? CaminhoFoto { get; set; }
}
