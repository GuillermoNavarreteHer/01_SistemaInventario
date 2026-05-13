using System.Data;
using Microsoft.Data.SqlClient;
using SistemaInventario.Models;

namespace SistemaInventario.Data
{
    public class ProductoRepository
    {
        private readonly string _connectionString;

        public ProductoRepository()
        {
            _connectionString = DatabaseConfig.ConnectionString;
        }

        // -------------------------------------------------------
        // Obtener todos los productos
        // -------------------------------------------------------
        public List<Producto> ObtenerTodos()
        {
            var lista = new List<Producto>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd  = new SqlCommand("sp_ObtenerProductos", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Producto
                {
                    ProductoID   = reader.GetInt32(reader.GetOrdinal("ProductoID")),
                    Codigo       = reader.GetString(reader.GetOrdinal("Codigo")),
                    Nombre       = reader.GetString(reader.GetOrdinal("Nombre")),
                    Categoria    = reader.GetString(reader.GetOrdinal("Categoria")),
                    PrecioVenta  = reader.GetDecimal(reader.GetOrdinal("PrecioVenta")),
                    Stock        = reader.GetInt32(reader.GetOrdinal("Stock")),
                    StockMinimo  = reader.GetInt32(reader.GetOrdinal("StockMinimo")),
                    EstadoStock  = reader.GetString(reader.GetOrdinal("EstadoStock"))
                });
            }

            return lista;
        }

        // -------------------------------------------------------
        // Insertar producto
        // -------------------------------------------------------
        public int Insertar(Producto p)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd  = new SqlCommand("sp_InsertarProducto", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Codigo",       p.Codigo);
            cmd.Parameters.AddWithValue("@Nombre",       p.Nombre);
            cmd.Parameters.AddWithValue("@Descripcion",  p.Descripcion);
            cmd.Parameters.AddWithValue("@CategoriaID",  p.CategoriaID);
            cmd.Parameters.AddWithValue("@PrecioCompra", p.PrecioCompra);
            cmd.Parameters.AddWithValue("@PrecioVenta",  p.PrecioVenta);
            cmd.Parameters.AddWithValue("@StockMinimo",  p.StockMinimo);

            conn.Open();
            var result = cmd.ExecuteScalar();
            return Convert.ToInt32(result);
        }

        // -------------------------------------------------------
        // Registrar movimiento de inventario
        // -------------------------------------------------------
        public void RegistrarMovimiento(int productoID, TipoMovimiento tipo, int cantidad, string observacion)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd  = new SqlCommand("sp_RegistrarMovimiento", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductoID",      productoID);
            cmd.Parameters.AddWithValue("@TipoMovimiento",  tipo.ToString());
            cmd.Parameters.AddWithValue("@Cantidad",        cantidad);
            cmd.Parameters.AddWithValue("@Observacion",     observacion);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // -------------------------------------------------------
        // Productos con bajo stock
        // -------------------------------------------------------
        public List<Producto> ObtenerBajoStock()
        {
            var lista = new List<Producto>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd  = new SqlCommand("sp_ProductosBajoStock", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Producto
                {
                    Codigo      = reader.GetString(reader.GetOrdinal("Codigo")),
                    Nombre      = reader.GetString(reader.GetOrdinal("Nombre")),
                    Stock       = reader.GetInt32(reader.GetOrdinal("Stock")),
                    StockMinimo = reader.GetInt32(reader.GetOrdinal("StockMinimo"))
                });
            }

            return lista;
        }

        // -------------------------------------------------------
        // Eliminar (baja lógica) por ID
        // -------------------------------------------------------
        public void Eliminar(int productoID)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd  = new SqlCommand(
                "UPDATE Productos SET Activo = 0 WHERE ProductoID = @id", conn);

            cmd.Parameters.AddWithValue("@id", productoID);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
