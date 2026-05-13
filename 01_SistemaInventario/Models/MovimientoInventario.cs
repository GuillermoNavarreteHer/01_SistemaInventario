namespace SistemaInventario.Models
{
    public enum TipoMovimiento
    {
        ENTRADA,
        SALIDA
    }

    public class MovimientoInventario
    {
        public int MovimientoID       { get; set; }
        public int ProductoID         { get; set; }
        public TipoMovimiento Tipo    { get; set; }
        public int Cantidad           { get; set; }
        public string Observacion     { get; set; } = string.Empty;
        public DateTime FechaMovimiento { get; set; }
    }
}
