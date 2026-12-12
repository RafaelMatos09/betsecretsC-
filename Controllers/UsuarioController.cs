using betsecrets.Interfaces.Services;
using betsecrets.Modelos.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace betsecrets.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : BaseController
    {
        private readonly IUsuarioService _usuarioService;
        private readonly ILogger<UsuarioController> _logger;

        public UsuarioController(IUsuarioService usuarioService, ILogger<UsuarioController> logger)
        {
            _usuarioService = usuarioService;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet("listar")]
        public async Task<IActionResult> ListarUsuarios()
        {
            try
            {
                var usuarios = await _usuarioService.ListarUsuarios();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao listar usuários");
                return StatusCode(503, new { mensagem = "Serviço de banco de dados indisponível. Verifique ConnectionStrings__Postgres no Render." });
            }
        }

        [AllowAnonymous]
        [HttpGet("login")]
        public async Task<IActionResult> Login([FromQuery] string email, [FromQuery] string senha)
        {
            try
            {
                var ip = ObterIpCliente();
                var sistemaOperacional = DetectarSistemaOperacional(Request.Headers.UserAgent.ToString());
                var result = await _usuarioService.Login(email, senha, ip, sistemaOperacional);

                if (result is null)
                    return Unauthorized(new { mensagem = "Email ou senha inválidos." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no login para {Email}", email);
                return StatusCode(503, new { mensagem = "Serviço de banco de dados indisponível. Verifique ConnectionStrings__Postgres no Render." });
            }
        }

        private string ObterIpCliente()
        {
            var forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwardedFor))
            {
                var primeiroIp = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(primeiroIp))
                    return primeiroIp;
            }

            var realIp = Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(realIp))
                return realIp.Trim();

            var remoteIp = HttpContext.Connection.RemoteIpAddress;
            if (remoteIp is null)
                return "desconhecido";

            if (remoteIp.IsIPv4MappedToIPv6)
                remoteIp = remoteIp.MapToIPv4();

            return remoteIp.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6
                && IPAddress.IsLoopback(remoteIp)
                    ? "127.0.0.1"
                    : remoteIp.ToString();
        }

        private static string DetectarSistemaOperacional(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return "Desconhecido";

            var ua = userAgent;

            if (ua.Contains("Windows NT", StringComparison.OrdinalIgnoreCase))
                return "Windows";
            if (ua.Contains("Android", StringComparison.OrdinalIgnoreCase))
                return "Android";
            if (ua.Contains("iPhone", StringComparison.OrdinalIgnoreCase) ||
                ua.Contains("iPad", StringComparison.OrdinalIgnoreCase))
                return "iOS";
            if (ua.Contains("Mac OS X", StringComparison.OrdinalIgnoreCase) ||
                ua.Contains("Macintosh", StringComparison.OrdinalIgnoreCase))
                return "macOS";
            if (ua.Contains("Linux", StringComparison.OrdinalIgnoreCase))
                return "Linux";
            if (ua.Contains("CrOS", StringComparison.OrdinalIgnoreCase))
                return "Chrome OS";

            return "Desconhecido";
        }

        [AllowAnonymous]
        [HttpPost("cadastro")]
        public async Task<IActionResult> Cadastro([FromBody] CadastroRequest request)
        {
            try
            {
                var result = await _usuarioService.Cadastrar(request);

                if (result is null)
                    return BadRequest(new { mensagem = "Não foi possível criar a conta. Verifique os dados informados." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no cadastro para {Email}", request.Email);
                return StatusCode(503, new { mensagem = "Serviço de banco de dados indisponível. Verifique ConnectionStrings__Postgres no Render." });
            }
        }
    }
}
