namespace SistemaInventario.Models
{
    public class Producto
    {
        public int ProductoID    { get; set; }
        public string Codigo     { get; set; } = string.Empty;
        public string Nombre     { get; set; } = string.Empty;
        public string Descripcion{ get; set; } = string.Empty;
        public int CategoriaID   { get; set; }
        public string Categoria  { get; set; } = string.Empty;
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta  { get; set; }
        public int Stock         { get; set; }
        public int StockMinimo   { get; set; }
        public string EstadoStock{ get; set; } = string.Empty;

        public override string ToString()
        {
            return $"[{Codigo}] {Nombre} | Stock: {Stock} | Precio: ${PrecioVenta:F2} | {EstadoStock}";
        }
    }
}
