
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortalTarefas.Web.Dtos;
using PortalTarefas.Web.Models;

namespace PortalTarefas.Web.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAntiforgery _antiforgery;

        public AuthController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IAntiforgery antiforgery)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _antiforgery = antiforgery;
        }

        // Obter token CSRF
        [HttpGet("csrf")]
        [AllowAnonymous]
        public IActionResult ObterCsrf()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

            Response.Headers.CacheControl = "no-store";

            return Ok(new { token = tokens.RequestToken });
        }

        // Realizar login
        [HttpPost("login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var usuario = await _userManager
                .FindByEmailAsync(request.Email);

            if (usuario == null)
                return Unauthorized(CriarErroLogin());

            var resultado = await _signInManager.PasswordSignInAsync(
                usuario,
                request.Password,
                isPersistent: false,
                lockoutOnFailure: true);

            if (!resultado.Succeeded)
                return Unauthorized(CriarErroLogin());

            var roles = await _userManager.GetRolesAsync(usuario);
            var claims = await _userManager.GetClaimsAsync(usuario);

            return Ok(new
            {
                email = usuario.Email,
                roles,
                permissoes = claims
                    .Where(c => c.Type == "permissao")
                    .Select(c => c.Value)
            });
        }

        // Consultar sessão atual
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return Unauthorized();

            var roles = await _userManager.GetRolesAsync(usuario);
            var claims = await _userManager.GetClaimsAsync(usuario);

            return Ok(new
            {
                email = usuario.Email,
                roles,
                permissoes = claims
                    .Where(c => c.Type == "permissao")
                    .Select(c => c.Value)
            });
        }

        // Encerrar sessão
        [HttpPost("logout")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return NoContent();
        }

        private static ProblemDetails CriarErroLogin()
        {
            return new ProblemDetails
            {
                Status = 401,
                Title = "Falha na autenticação",
                Detail = "E-mail ou senha inválidos."
            };
        }
    }
}
