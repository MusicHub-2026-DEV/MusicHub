using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MusicHub.Services;
using MusicHub.ViewModels;

namespace MusicHub.Controllers;

public class HomeController : Controller
{
    private readonly CatalogoService _catalogo;

    public HomeController(CatalogoService catalogo)
    {
        _catalogo = catalogo;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            Hits = await _catalogo.MaisCurtidasAsync(4),

            TopTracks = await _catalogo.MaisCurtidasAsync(10),

            Trending = await _catalogo.AlbunsEmAltaAsync(4),

            Releases = (await _catalogo.ListarAlbunsAsync(null)).Take(5).ToList()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    // A página de erro também é chamada no lugar de um POST que falhou (ex.: arquivo grande demais).
    // Sem isso, o filtro global de antiforgery barraria a própria página de erro.
    [IgnoreAntiforgeryToken]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
