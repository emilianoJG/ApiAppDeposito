namespace ApiAppDeposito.Features.Controlar.Models
{
    public class BultoDTO
    {
        public int? Codigo { get; set; }
        public string? Articulo { get; set; }
        public string? Marca { get; set; }
        public string? Fabrica { get; set; }
        public string? Posicion { get; set; }
        public int? Cantidad { get; set; }
        public DateTime? Fecha_Salida { get; set; }
        public TimeOnly? Hora_Salida { get; set; }
        public int? Codigo_Salida { get; set; }
        public bool? Perdido { get; set; }
        public DateTime? Perdido_Fecha {  get; set; }
        public bool? Control {  get; set; }
        public DateTime? Control_Fecha { get; set; }        
    }
}
