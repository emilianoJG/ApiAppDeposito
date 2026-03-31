namespace ApiAppDeposito.Models
{
    public class Bulto
    {
        public int Id { get; set; }
        public int Codigo { get; set; }
        public string? Articulo { get; set; }
        public string? Marca { get; set; }
        public string? Fabrica { get; set; }
        public string? Posicion { get; set; }
        public int? Cantidad { get; set; }
        /*public required int Medida_1 { get; set; }
        public required int Medida_2 { get; set; }
        public required int Medida_3 { get; set; }
        public required int Volumen { get; set; }
        public required int Peso { get; set; }
        public required string Ref_Ingr { get; set; }*/
        public DateTime? Fecha_Ingr { get; set; }
        public TimeOnly? Hora_Ingr { get; set; }
        //public required int Codigo_Ing { get; set; }
        public DateTime? Fecha_Sal { get; set; }
        public TimeOnly? Hora_Sal { get; set; }
        /*public required int Codigo_Sal { get; set; }
        public required string Ref_Sal { get; set; }
        public required int Trae { get; set; }*/
        public bool? Perdido { get; set; }
        public DateTime? Perdido_Fe { get; set; }
        public bool? Control { get; set; }
        public DateTime? Control_Fe { get; set; }
        public int? Guardado_R { get; set; }
        public int? NroControl { get; set; }
        public int? RecordNumber { get; set; }
        public int? Operador_Movimientos { get; set; }
    }
}
