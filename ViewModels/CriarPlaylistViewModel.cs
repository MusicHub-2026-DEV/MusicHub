using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MusicHub.ViewModels;

// Formulário da tela "Criar playlist" (PlaylistController.Criar).
// Os tamanhos são os mesmos das colunas da tabela Playlist (Nome VARCHAR(60), Descricao VARCHAR(150)).
public class CriarPlaylistViewModel
{
    [Required(ErrorMessage = "Dê um nome para a sua playlist.")]
    [StringLength(60, ErrorMessage = "O nome pode ter no máximo 60 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "A descrição pode ter no máximo 150 caracteres.")]
    public string? Descricao { get; set; }

    public bool Publico { get; set; }

    // foto de capa (opcional). Formato e tamanho são conferidos no controller
    public IFormFile? Capa { get; set; }

    // ids das músicas, na ordem em que o usuário adicionou (o JS cria um <input name="Musicas"> por música)
    public List<int> Musicas { get; set; } = new();

    // Só para a tela: quando o formulário volta com erro, as músicas escolhidas aparecem de novo
    public List<MusicaResumo> MusicasSelecionadas { get; set; } = new();

    // Só para a tela no modo Editar (preenchidos pelo controller): a playlist editada e a capa atual
    [BindNever]
    public int? IdPlaylist { get; set; }

    [BindNever]
    public string? CaminhoFoto { get; set; }
}

// Música do jeito que o JS da tela usa (lista da playlist e resultado da busca)
public class MusicaResumo
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Artistas { get; set; } = string.Empty;
    public string? Capa { get; set; }
    public int Duracao { get; set; } // em segundos
    public bool Explicito { get; set; }
}
