namespace ApiAppDeposito.Features.Controlar.Models
{
    public class CierreControlRequest
    {
        public int Operador { get; set; }
        public string? PosicionSeleccionada { get; set; }
        public List<BultoControlar> Bultos { get; set; } = new();
    }
}
