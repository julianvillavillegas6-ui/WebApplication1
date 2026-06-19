using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly FintechService _fintechService;

        public LoginController(FintechService fintechService)
        {
            _fintechService = fintechService;
        }

        [HttpGet("token")]
        public async Task<IActionResult> ObtenerToken()
        {
            var resultado = await _fintechService.ObtenerToken();

            return Ok(resultado);
        }
    }
}