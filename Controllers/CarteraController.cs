using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarteraController : ControllerBase
    {
        private readonly FintechService _fintechService;

        public CarteraController(FintechService fintechService)
        {
            _fintechService = fintechService;
        }

        [HttpGet("todos")]
        public async Task<IActionResult> ObtenerCartera()
        {
            var resultado = await _fintechService.ObtenerCartera();

            return Ok(resultado);
        }

        [HttpGet("morosos")]
        public async Task<IActionResult> ObtenerMorosos()
        {
            var resultado = await _fintechService.ObtenerMorosos();

            return Ok(resultado);
        }
        [HttpGet("estado/{estado}")]
        public async Task<IActionResult> ObtenerPorEstado(string estado)
        {
            var resultado = await _fintechService.ObtenerPorEstado(estado);

            return Ok(resultado);
        }
        [HttpGet("resumen")]
        public async Task<IActionResult> ObtenerResumen()
        {
            var resultado = await _fintechService.ObtenerResumen();

            return Ok(resultado);
        }
        [HttpGet("identificacion/{identificacion}")]
        public async Task<IActionResult> ObtenerPorIdentificacion(long identificacion)
        {
            var resultado = await _fintechService.ObtenerPorIdentificacion(identificacion);

            if (resultado == null)
            {
                return NotFound("Cliente no encontrado");
            }

            return Ok(resultado);
        }
        [HttpGet("correo/{correo}")]
        public async Task<IActionResult> ObtenerPorCorreo(string correo)
        {
            var resultado = await _fintechService.ObtenerPorCorreo(correo);

            if (resultado == null)
            {
                return NotFound("Cliente no encontrado");
            }

            return Ok(resultado);
        }
        [HttpGet("telefono/{telefono}")]
        public async Task<IActionResult> ObtenerPorTelefono(string telefono)
        {
            var resultado = await _fintechService.ObtenerPorTelefono(telefono);

            if (resultado == null)
            {
                return NotFound("Cliente no encontrado");
            }

            return Ok(resultado);
        }
        [HttpGet("estadisticas")]
        public async Task<IActionResult> ObtenerEstadisticas()
        {
            var resultado = await _fintechService.ObtenerEstadisticas();

            return Ok(resultado);
        }
        [HttpGet("topdeudores")]
        public async Task<IActionResult> ObtenerTopDeudores()
        {
            var resultado = await _fintechService.ObtenerTopDeudores();

            return Ok(resultado);
        }
    }
}