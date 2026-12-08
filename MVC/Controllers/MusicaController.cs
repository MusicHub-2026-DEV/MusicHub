using Microsoft.AspNetCore.Mvc;

namespace MusicHub.Controllers
{
    [Route("Admin/Musica")]
    public class MusicaController : Controller
    {
        // GET /Admin/Musica
        [HttpGet("")]
        public IActionResult Index()
        {
            return View("~/Views/Admin/Musica/Index.cshtml");
        }

        // GET /Admin/Musica/Cadastrar
        [HttpGet("Cadastrar")]
        public IActionResult Cadastrar()
        {
            return View("~/Views/Admin/Musica/Cadastrar.cshtml");
        }

        // GET /Admin/Musica/Editar/5
        [HttpGet("Editar/{id:int}")]
        public IActionResult Editar(int id)
        {
            return View("~/Views/Admin/Musica/Editar.cshtml");
        }
    }
}
