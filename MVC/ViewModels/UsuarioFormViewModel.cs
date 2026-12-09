using System.ComponentModel.DataAnnotations;

namespace MusicHub.ViewModels;

/// <summary>Dados do formulário de cadastro/edição de usuário (admin).</summary>
public class UsuarioFormViewModel
{
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(50, ErrorMessage = "O nome deve ter no máximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres.")]
    public string Email { get; set; } = string.Empty;

    // Obrigatória no cadastro; na edição, vazia = manter a senha atual (regra no controller)
    [DataType(DataType.Password)]
    [MinLength(8, ErrorMessage = "A senha deve ter no mínimo 8 caracteres.")]
    [StringLength(100, ErrorMessage = "A senha deve ter no máximo 100 caracteres.")]
    public string? Senha { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Senha), ErrorMessage = "As senhas não conferem.")]
    public string? ConfirmarSenha { get; set; }

    [RegularExpression("^(usuario|administrador)$", ErrorMessage = "Perfil inválido.")]
    public string Perfil { get; set; } = "usuario";

    [RegularExpression("^(ativo|inativo)$", ErrorMessage = "Status inválido.")]
    public string Status { get; set; } = "ativo";

    public bool EhEdicao => IdUsuario > 0;
}