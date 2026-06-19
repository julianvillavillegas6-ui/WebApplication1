using System.Text.Json.Serialization;

namespace WebApplication1.Models
{
    public class Cartera
    {
        [JsonPropertyName("IDENTIFICACION")]
        public long Identificacion { get; set; }

        [JsonPropertyName("PRIMER NOMBRE")]
        public string? PrimerNombre { get; set; }

        [JsonPropertyName("SEGUNDO NOMBRE")]
        public string? SegundoNombre { get; set; }

        [JsonPropertyName("PRIMER APELLIDO")]
        public string? PrimerApellido { get; set; }

        [JsonPropertyName("SEGUNDO APELLIDO")]
        public string? SegundoApellido { get; set; }

        [JsonPropertyName("TARJETA TERMINADA EN")]
        public int TarjetaTerminadaEn { get; set; }

        [JsonPropertyName("CUPO")]
        public decimal Cupo { get; set; }

        [JsonPropertyName("TELEFONO")]
        public string? Telefono { get; set; }

        [JsonPropertyName("CORREO")]
        public string? Correo { get; set; }

        [JsonPropertyName("ESTADO CARTERA")]
        public string? EstadoCartera { get; set; }

        [JsonPropertyName("DEUDA")]
        public decimal Deuda { get; set; }

        [JsonPropertyName("DIAS EN MORA")]
        public int DiasEnMora { get; set; }
    }
}