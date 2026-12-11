using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MusicHub.Data;

namespace MusicHub.Controllers
{
    [Authorize(Roles = "Administrador")]
    [Route("Admin/Album")]
    public class AlbumAdminController : Controller
    {
        private const string ViewLista = "~/Views/Admin/Album/Index.cshtml";
        private const string ViewCadastrar = "~/Views/Admin/Album/Cadastrar.cshtml";
        private const string ViewEditar = "~/Views/Admin/Album/Editar.cshtml";

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AlbumAdminController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        private async Task CarregarGeneros()
        {
            ViewBag.Generos = await _context.Genero.OrderBy(g => g.Nome).ToListAsync();
        }

        private async Task CarregarArtista(List<int>? idArtistaAtual = null)
        {
            idArtistaAtual ??= new List<int>();
            ViewBag.Artistas = await _context.Artista.Where(a => !a.Excluido || idArtistaAtual.Contains(a.IdArtista)).OrderBy(a => a.Nome).ToListAsync();
        }

        

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Cadastrar()
        {
            return View();
        }

        
    }
}