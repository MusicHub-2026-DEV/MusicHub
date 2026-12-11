using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub.Data;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

/// <summary>
/// Dashboard do painel admin (/Admin): resumo da biblioteca, músicas cadastradas por mês e gêneros.
/// Tudo vem do DataCadastro e das contagens das tabelas (o banco não guarda reproduções).
/// </summary>
[Authorize(Roles = "Administrador")]
[Route("Admin")]
public class DashboardAdminController : Controller
{
    private const string ViewDashboard = "~/Views/Admin/Index.cshtml";

    private static readonly string[] NomesMeses = ["Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "Jul", "Ago", "Set", "Out", "Nov", "Dez"];

    // a rosca tem 5 cores: os 4 gêneros com mais músicas e o resto junto em "Outros"
    private const int GenerosNaRosca = 4;

    private readonly AppDbContext _context;

    public DashboardAdminController(AppDbContext context)
    {
        _context = context;
    }

    // GET /Admin
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var hoje = DateTime.Today;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
        var inicioMesAnterior = inicioMes.AddMonths(-1);

        var model = new DashboardViewModel();

        // ---------- Cartões: total + quantos entraram neste mês e no anterior ----------
        var musicas = _context.Musica.Where(m => !m.Excluido);
        var artistas = _context.Artista.Where(a => !a.Excluido);
        var albuns = _context.Album.Where(a => !a.Excluido);
        var usuarios = _context.Usuario.Where(u => !u.Excluido);

        model.Cartoes.Add(new DashboardCartao
        {
            Rotulo = "Músicas",
            Icone = "fa-music",
            Total = await musicas.CountAsync(),
            NovosMes = await musicas.CountAsync(m => m.DataCadastro >= inicioMes),
            NovosMesAnterior = await musicas.CountAsync(m => m.DataCadastro >= inicioMesAnterior && m.DataCadastro < inicioMes)
        });

        model.Cartoes.Add(new DashboardCartao
        {
            Rotulo = "Artistas",
            Icone = "fa-microphone-lines",
            Total = await artistas.CountAsync(),
            NovosMes = await artistas.CountAsync(a => a.DataCadastro >= inicioMes),
            NovosMesAnterior = await artistas.CountAsync(a => a.DataCadastro >= inicioMesAnterior && a.DataCadastro < inicioMes)
        });

        model.Cartoes.Add(new DashboardCartao
        {
            Rotulo = "Álbuns",
            Icone = "fa-compact-disc",
            Total = await albuns.CountAsync(),
            NovosMes = await albuns.CountAsync(a => a.DataCadastro >= inicioMes),
            NovosMesAnterior = await albuns.CountAsync(a => a.DataCadastro >= inicioMesAnterior && a.DataCadastro < inicioMes)
        });

        model.Cartoes.Add(new DashboardCartao
        {
            Rotulo = "Usuários",
            Icone = "fa-users",
            Total = await usuarios.CountAsync(),
            NovosMes = await usuarios.CountAsync(u => u.DataCadastro >= inicioMes),
            NovosMesAnterior = await usuarios.CountAsync(u => u.DataCadastro >= inicioMesAnterior && u.DataCadastro < inicioMes)
        });

        // ---------- Barras: músicas cadastradas em cada um dos últimos 12 meses ----------
        var inicio12Meses = inicioMes.AddMonths(-11);

        var porMes = await musicas
            .Where(m => m.DataCadastro >= inicio12Meses)
            .GroupBy(m => new { m.DataCadastro.Year, m.DataCadastro.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Quantidade = g.Count() })
            .ToListAsync();

        // mês sem cadastro também aparece (com barra vazia)
        for (int i = 0; i < 12; i++)
        {
            var mes = inicio12Meses.AddMonths(i);

            model.Meses.Add(new DashboardMes
            {
                Rotulo = NomesMeses[mes.Month - 1],
                Quantidade = porMes.FirstOrDefault(p => p.Year == mes.Year && p.Month == mes.Month)?.Quantidade ?? 0,
                Atual = i == 11
            });
        }

        // a barra do mês com mais cadastros ocupa a altura toda; as outras são proporcionais
        var maior = model.Meses.Max(m => m.Quantidade);
        foreach (var mes in model.Meses)
            mes.Altura = maior == 0 ? 0 : (int)Math.Round(mes.Quantidade * 100.0 / maior);

        // ---------- Rosca: músicas por gênero (o gênero vem do álbum) ----------
        var porGenero = await musicas
            .Where(m => !m.IdAlbumNavigation.Excluido)
            .GroupBy(m => m.IdAlbumNavigation.IdGeneroNavigation.Nome)
            .Select(g => new { Nome = g.Key, Quantidade = g.Count() })
            .OrderByDescending(g => g.Quantidade)
            .ToListAsync();

        var totalGeneros = porGenero.Sum(g => g.Quantidade);

        if (totalGeneros > 0)
        {
            model.Generos = porGenero
                .Take(GenerosNaRosca)
                .Select(g => new DashboardGenero { Nome = g.Nome, Quantidade = g.Quantidade })
                .ToList();

            var resto = porGenero.Skip(GenerosNaRosca).Sum(g => g.Quantidade);
            if (resto > 0)
                model.Generos.Add(new DashboardGenero { Nome = "Outros", Quantidade = resto });

            foreach (var genero in model.Generos)
                genero.Percentual = (int)Math.Round(genero.Quantidade * 100.0 / totalGeneros);
        }

        return View(ViewDashboard, model);
    }
}
