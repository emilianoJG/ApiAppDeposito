namespace ApiAppDeposito.Features.Controlar.Models
{
    public class BultoControlar
    {
        public BultoDTO Bultos { get; set; } = new();
        public bool EsSeleccionado {  get; set; }
        public bool EsAgregado { get; set; }
        public bool EsFaltante { get; set; }
    }
}
