namespace ApiAppDeposito.Features.SinUbicar.Models
{
    public class Filtros
    {
        public string? Posicion {  get; set; }
        public string? Marca { get; set; }
        //public DateTime? Fecha_Ingr { get; set; }
        public List<DateTime>? Fechas_Ingr { get; set; }
    }
}
