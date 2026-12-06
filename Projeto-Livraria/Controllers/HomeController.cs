using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projeto_Livraria.Models;
using System.Diagnostics;

namespace Projeto_Livraria.Controllers
{
    public class HomeController : Controller
    {
        // GET /Home/Index
        public IActionResult Index() => View();

        [AllowAnonymous]
        public IActionResult Error() => View();
    }
}
