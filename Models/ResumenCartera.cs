namespace WebApplication1.Models
{
    public class ResumenCartera
    {
        public int TotalClientes { get; set; }

        public decimal TotalDeuda { get; set; }

        public int Morosos { get; set; }

        public int Prejuridico { get; set; }

        public int CobroJuridico { get; set; }

        public int DudosoRecaudo { get; set; }
    }
}