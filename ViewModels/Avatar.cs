namespace MusicHub.ViewModels;

// Avatar do usuário: a foto (guardada numa claim no login) ou, sem foto, as iniciais.
// Fica num lugar só para o cabeçalho do site, a barra do admin e a lista de usuários mostrarem a mesma coisa.
public static class Avatar
{
    // claim com o caminho da foto (Usuario.CaminhoFoto); gravada no login e atualizada ao editar o perfil
    public const string ClaimFoto = "foto";

    // 1ª letra do primeiro e do último nome, só letras e números ("Lucas da Costa" → "LC", "Q <b>" → "QB").
    // Nome de uma palavra só fica com uma letra
    public static string Iniciais(string? nome)
    {
        var letras = (nome ?? "")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(parte => parte.FirstOrDefault(char.IsLetterOrDigit))
            .Where(letra => letra != default)
            .ToList();

        if (letras.Count == 0) return "?";

        return (letras.Count == 1 ? $"{letras[0]}" : $"{letras[0]}{letras[^1]}").ToUpper();
    }
}
