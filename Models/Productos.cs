namespace ApiAppDeposito.Models
{
    public class Productos
    {
        public int Id { get; set; }
        public string? Articulo { get; set; }
        public string? Marca { get; set; }
        public int Cantidad { get; set; }
        public string? CodigoRsf { get; set; }
        public string? CodigoBar { get; set; }
        public string? Fabrica { get; set; }
        public int Retardado { get; set; }
        public int Stock_Reta { get; set; }
        public int Stock { get; set; }
        public int PromedioVta { get; set; }
        public int Dep3 { get; set; }
        public int Estanteria { get; set; }
        public int MaximoEstant { get; set; }
    }
}
