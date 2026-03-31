namespace ApiAppDeposito.Features.SinUbicar.Models
{
    public class CierreSinUbicarRequest
    {
        public int Operador { get; set; }
        public string? PosicionSeleccionada { get; set; }
        public List<int>? Bulto { get; set; }

    }
}
