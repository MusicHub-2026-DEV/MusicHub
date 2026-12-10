using Microsoft.AspNetCore.Mvc;
using MusicHub.Models;
using MusicHub.Services;

namespace MusicHub.Controllers;

public class BuscaController : Controller
{
    private readonly CatalogoService _catalogo;

    public BuscaController(CatalogoService catalogo)
    {
        _catalogo = catalogo;
    }

    // quantidade vem do botão "Mostrar mais" (?quantidade=20, 30...). Limitada a 100 pra ninguém pedir 10 mil pela URL
    public async Task<IActionResult> Index(string? q, int quantidade = 10)
    {
        quantidade = Math.Clamp(quantidade, 10, 100);
        ViewData["Quantidade"] = quantidade;

        if (String.IsNullOrWhiteSpace(q))
            return View(new List<Musica>());

        var musicas = await _catalogo.BuscarMusicasAsync(q, quantidade);
        return View(musicas);
    }
}
