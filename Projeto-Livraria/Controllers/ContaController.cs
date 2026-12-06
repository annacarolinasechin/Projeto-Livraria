using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Projeto_Livraria.Models;
using System.Security.Claims;

namespace Projeto_Livraria.Controllers
{
    public class ContaController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<Login> _hasher;

        public ContaController(AppDbContext db, IPasswordHasher<Login> hasher)
        {
            _db = db;
            _hasher = hasher;
        }

        // GET /Conta/Login
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View(new LoginViewModel());
        }

        // POST /Conta/Login
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim().ToLowerInvariant();
            var usuario = await _db.Logins.FirstOrDefaultAsync(l => l.Email == email);

            // Mensagem única para e-mail inexistente ou senha errada (não revela qual falhou)
            var resultado = usuario is null
                ? PasswordVerificationResult.Failed
                : _hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, model.Senha);

            if (usuario is null || resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "E-mail ou senha incorretos.");
                return View(model);
            }

            // Atualiza o hash se o algoritmo do PasswordHasher mudou
            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.SenhaHash = _hasher.HashPassword(usuario, model.Senha);
                await _db.SaveChangesAsync();
            }

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email)
        };
            var identity = new ClaimsIdentity(claims, "Cookies");
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }

        // GET /Conta/Registrar
        [HttpGet]
        public IActionResult Registrar() => View(new RegistrarViewModel());

        // POST /Conta/Registrar  (cria usuário já com hash; nunca grava texto plano)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(RegistrarViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim().ToLowerInvariant();
            if (await _db.Logins.AnyAsync(l => l.Email == email))
            {
                ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");
                return View(model);
            }

            var usuario = new Login { Nome = model.Nome.Trim(), Email = email };
            usuario.SenhaHash = _hasher.HashPassword(usuario, model.Senha);
            // usuario.Senha permanece null de propósito

            _db.Logins.Add(usuario);
            await _db.SaveChangesAsync();

            TempData["Sucesso"] = "Conta criada. Entre com seu e-mail e senha.";
            return RedirectToAction(nameof(Login));
        }

        // POST /Conta/Sair
        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Sair()
        {
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToAction(nameof(Login));
        }
    }
}