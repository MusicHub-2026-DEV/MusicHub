using MusicHub.Models;

namespace MusicHub.ViewModels;

/// <summary>Listagem de artistas do painel admin (filtros, abas e paginação).</summary>
public class ArtistaAdminViewModel
{
    public List<ArtistaAdminItem> Itens { get; set; } = new();
    public List<Genero> Generos { get; set; } = new();

    // Filtros atuais
    public string? Busca { get; set; }
    public string? Status { get; set; }
    public int? Genero { get; set; }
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

public class ArtistaAdminItem
{
    public int IdArtista { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? CaminhoFoto { get; set; }
    public bool Excluido { get; set; }
    public int TotalAlbuns { get; set; }
    public int TotalMusicas { get; set; }
}