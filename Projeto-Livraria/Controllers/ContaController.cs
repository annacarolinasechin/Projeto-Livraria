using Microsoft.AspNetCore.Mvc;

namespace Projeto_Livraria.Controllers
{
    public class ContaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
