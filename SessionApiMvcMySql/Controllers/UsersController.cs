using Microsoft.AspNetCore.Mvc;
using SessionApiMvcMySql.Services;
using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace SessionApiMvcMySql.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly SessaoService _sessaoService;
        private readonly ISessaoCache _cache;
        private readonly IConfiguration _config;

        public UsersController(SessaoService sessaoService, ISessaoCache cache, IConfiguration config)
        {
            _sessaoService = sessaoService;
            _cache = cache;
            _config = config;
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            var info = new
            {
                name = "Sessao API (MySQL + Redis)",
                status = "ok",
                mysql = new
                {
                    host = Environment.GetEnvironmentVariable("MYSQL_HOST") ?? "127.0.0.1",
                    port = Environment.GetEnvironmentVariable("MYSQL_PORT") ?? "3306",
                    db = Environment.GetEnvironmentVariable("MYSQL_DB") ?? "ecommerce",
                    user = Environment.GetEnvironmentVariable("MYSQL_USER") ?? "root"
                },
                redis = Environment.GetEnvironmentVariable("REDIS_CONN") ?? "localhost:6379",
                sessionTtlMinutes = int.TryParse(Environment.GetEnvironmentVariable("SESSION_TTL_MINUTES"), out var x) ? x : 15
            };
            return Ok(info);
        }

        [HttpPost("login/{usuarioId}")]
        public async Task<IActionResult> Login(string usuarioId)
        {
            if (string.IsNullOrWhiteSpace(usuarioId)) return BadRequest(new { error = "usuarioId inválido." });

            var usuario = await _sessaoService.ObterSessaoUsuarioAsync(usuarioId, HttpContext.RequestAborted);
            if (usuario is null) return NotFound(new { error = "Usuário não encontrado." });

            return Ok(new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                UltimoAcesso = usuario.UltimoAcesso
            });
        }

        [HttpDelete("logout/{usuarioId}")]
        public async Task<IActionResult> Logout(string usuarioId)
        {
            if (string.IsNullOrWhiteSpace(usuarioId)) return BadRequest(new { error = "usuarioId inválido." });

            await _cache.RemoverAsync(usuarioId);
            return NoContent();
        }
    }
}
