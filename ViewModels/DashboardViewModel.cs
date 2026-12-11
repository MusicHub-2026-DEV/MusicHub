namespace MusicHub.ViewModels;

public class DashboardViewModel
{
    public List<DashboardCartao> Cartoes { get; set; } = new();

    public List<DashboardMes> Meses { get; set; } = new();

    public List<DashboardGenero> Generos { get; set; } = new();
}

public class DashboardCartao
{
    public string Rotulo { get; set; } = string.Empty;
    public string Icone { get; set; } = string.Empty;
    public int Total { get; set; }
    public int NovosMes { get; set; }
    public int NovosMesAnterior { get; set; }
}

public class DashboardMes
{
    public string Rotulo { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public int Altura { get; set; }
    public bool Atual { get; set; }
}

public class DashboardGenero
{
    public string Nome { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public int Percentual { get; set; }
}
