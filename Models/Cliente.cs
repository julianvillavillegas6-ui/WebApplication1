namespace WebApplication1.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Deuda { get; set; }
        public bool Activo { get; set; }
    }
}