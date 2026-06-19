using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class FintechService
    {
        private readonly HttpClient _httpClient;

        public FintechService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Método para obtener el token
        public async Task<string> ObtenerToken()
        {
            var login = new LoginRequest
            {
                Usuario = "101Practicantes.2026",
                Clave = "101SOFT,.2026*"
            };

            var json = JsonSerializer.Serialize(login);

            var contenido = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var respuesta = await _httpClient.PostAsync(
                "https://api.101fintech.com/Login/Token",
                contenido);

            var resultado = await respuesta.Content.ReadAsStringAsync();

            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(
                resultado,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return tokenResponse?.Datos ?? "";
        }

        // Método para obtener toda la cartera
        public async Task<List<Cartera>> ObtenerCartera()
        {
            var token = await ObtenerToken();

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var respuesta = await _httpClient.GetAsync(
                "https://api.101fintech.com/TarjetaCredito/ConsultaCartera");

            respuesta.EnsureSuccessStatusCode();

            var resultado = await respuesta.Content.ReadAsStringAsync();

            // Corregir el JSON si viene sin corchetes
            resultado = resultado.Trim();

            if (!resultado.StartsWith("["))
            {
                resultado = "[" + resultado + "]";
            }

            var cartera = JsonSerializer.Deserialize<List<Cartera>>(
                resultado,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            return cartera ?? new List<Cartera>();
        }

        // Obtener clientes con días en mora
        public async Task<List<Cartera>> ObtenerMorosos()
        {
            var cartera = await ObtenerCartera();

            return cartera
                .Where(c => c.DiasEnMora > 0)
                .ToList();
        }

        // Obtener clientes por estado de cartera
        public async Task<List<Cartera>> ObtenerPorEstado(string estado)
        {
            var cartera = await ObtenerCartera();

            return cartera
                .Where(c =>
                    c.EstadoCartera != null &&
                    c.EstadoCartera.Equals(
                        estado,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        public async Task<ResumenCartera> ObtenerResumen()
        {
            var cartera = await ObtenerCartera();

            var resumen = new ResumenCartera();

            resumen.TotalClientes = cartera.Count();

            resumen.TotalDeuda = cartera.Sum(c => c.Deuda);

            resumen.Morosos = cartera.Count(c =>
                c.EstadoCartera == "MOROSO");

            resumen.Prejuridico = cartera.Count(c =>
                c.EstadoCartera == "PREJURIDICO");

            resumen.CobroJuridico = cartera.Count(c =>
                c.EstadoCartera == "COBRO JURIDICO");

            resumen.DudosoRecaudo = cartera.Count(c =>
                c.EstadoCartera == "DUDOSO RECAUDO");

            return resumen;
        }
        public async Task<Cartera?> ObtenerPorIdentificacion(long identificacion)
        {
            var cartera = await ObtenerCartera();

            return cartera.FirstOrDefault(c =>
                c.Identificacion == identificacion);
        }

        public async Task<Cartera?> ObtenerPorCorreo(string correo)
        {
            var cartera = await ObtenerCartera();

            return cartera.FirstOrDefault(c =>
                c.Correo != null &&
                c.Correo.Equals(correo, StringComparison.OrdinalIgnoreCase));
        }
        public async Task<Cartera?> ObtenerPorTelefono(string telefono)
        {
            var cartera = await ObtenerCartera();

            return cartera.FirstOrDefault(c =>
                c.Telefono != null &&
                c.Telefono.Equals(telefono, StringComparison.OrdinalIgnoreCase));
        }
        public async Task<List<EstadisticaEstado>> ObtenerEstadisticas()
        {
            var cartera = await ObtenerCartera();

            var estadisticas = cartera
                .GroupBy(c => c.EstadoCartera)
                .Select(g => new EstadisticaEstado
                {
                    Estado = g.Key ?? "SIN ESTADO",
                    CantidadClientes = g.Count(),
                    TotalDeuda = g.Sum(x => x.Deuda)
                })
                .ToList();

            return estadisticas;
        }
        public async Task<List<Cartera>> ObtenerTopDeudores(int cantidad = 10)
        {
            var cartera = await ObtenerCartera();

            return cartera
                .OrderByDescending(c => c.Deuda)
                .Take(cantidad)
                .ToList();
        }
    }
}