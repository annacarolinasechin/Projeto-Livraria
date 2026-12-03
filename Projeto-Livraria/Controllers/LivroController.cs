using Microsoft.AspNetCore.Mvc;

namespace Projeto_Livraria.Controllers
{
    public class LivroController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
