using Microsoft.AspNetCore.Mvc;
using Projeto_Livraria.Models;

namespace Projeto_Livraria.Controllers
{
    public class LivroController : Controller
    {
        private readonly AppDbContext _db;

        public LivroController(AppDbContext db) => _db = db;

        // GET /Livro
        public async Task<IActionResult> Index()
            => View(await _db.Livros.OrderBy(l => l.Nome).ToListAsync());

        // GET /Livro/Cadastrar
        [HttpGet]
        public IActionResult Cadastrar() => View(new Livro());

        // POST /Livro/Cadastrar
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(Livro livro)
        {
            livro.Isbn = livro.Isbn?.Trim() ?? string.Empty;

            if (await _db.Livros.AnyAsync(l => l.Isbn == livro.Isbn))
                ModelState.AddModelError(nameof(livro.Isbn), "Já existe um livro com este ISBN.");

            if (!ModelState.IsValid) return View(livro);

            _db.Livros.Add(livro);
            await _db.SaveChangesAsync();

            TempData["Sucesso"] = $"O livro “{livro.Nome}” foi cadastrado.";
            return RedirectToAction(nameof(Index));
        }
    }

}