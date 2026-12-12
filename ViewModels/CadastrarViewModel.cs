using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

public class CadastrarViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(50, ErrorMessage = "O nome deve ter no máximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    [MinLength(8, ErrorMessage = "A senha deve possuir pelo menos 8 caracteres.")]
    public string Senha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a confirmação da senha.")]
    [Compare("Senha", ErrorMessage = "As senhas não são iguais")]
    public string ConfirmarSenha { get; set; } = string.Empty;

    public IFormFile? Foto { get; set; }
}