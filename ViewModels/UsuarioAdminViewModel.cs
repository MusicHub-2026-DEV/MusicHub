namespace MusicHub.ViewModels;

/// <summary>Listagem de usuários do painel admin (filtros, abas e paginação).</summary>
public class UsuarioAdminViewModel
{
    public List<UsuarioAdminItem> Itens { get; set; } = new();

    // Filtros atuais
    public string? Busca { get; set; }
    public string? Status { get; set; }
    public string? Perfil { get; set; }
    public string Ordem { get; set; } = "recentes";

    // Contagens das abas
    public int TotalTodos { get; set; }
    public int TotalAtivos { get; set; }
    public int TotalInativos => TotalTodos - TotalAtivos;

    // Paginação
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalFiltrado { get; set; }
    public int PrimeiroItem { get; set; }
    public int UltimoItem { get; set; }
}

public class UsuarioAdminItem
{
    public int IdUsuario { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? CaminhoFoto { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Excluido { get; set; }
    public bool EhAdmin { get; set; }

    // Iniciais dos dois primeiros nomes (ex.: "Lucas Costa" → "LC"), usadas quando não há foto
    public string Iniciais => string.Concat(
        Nome.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(n => n[0])
    ).ToUpper();
}
