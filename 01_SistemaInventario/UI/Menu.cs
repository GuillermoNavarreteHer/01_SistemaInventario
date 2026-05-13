using SistemaInventario.Data;
using SistemaInventario.Models;

namespace SistemaInventario.UI
{
    public class Menu
    {
        private readonly ProductoRepository _repo = new();

        public void MostrarMenuPrincipal()
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════╗");
                Console.WriteLine("║      SISTEMA DE INVENTARIO v1.0      ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.ResetColor();
                Console.WriteLine("\n  1. Ver todos los productos");
                Console.WriteLine("  2. Agregar producto");
                Console.WriteLine("  3. Registrar entrada de stock");
                Console.WriteLine("  4. Registrar salida de stock");
                Console.WriteLine("  5. Reporte de bajo stock");
                Console.WriteLine("  6. Eliminar producto");
                Console.WriteLine("  0. Salir");
                Console.Write("\nSelecciona una opción: ");

                switch (Console.ReadLine())
                {
                    case "1": VerProductos();      break;
                    case "2": AgregarProducto();   break;
                    case "3": RegistrarMovimiento(TipoMovimiento.ENTRADA); break;
                    case "4": RegistrarMovimiento(TipoMovimiento.SALIDA);  break;
                    case "5": ReporteBajoStock();  break;
                    case "6": EliminarProducto();  break;
                    case "0": salir = true;        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        Pausa();
                        break;
                }
            }
        }

        private void VerProductos()
        {
            Console.Clear();
            Console.WriteLine("=== LISTADO DE PRODUCTOS ===\n");
            var productos = _repo.ObtenerTodos();

            if (!productos.Any())
            {
                Console.WriteLine("No hay productos registrados.");
            }
            else
            {
                foreach (var p in productos)
                    Console.WriteLine(p);
            }

            Pausa();
        }

        private void AgregarProducto()
        {
            Console.Clear();
            Console.WriteLine("=== AGREGAR PRODUCTO ===\n");

            var p = new Producto();

            Console.Write("Código:        "); p.Codigo       = Console.ReadLine()!;
            Console.Write("Nombre:        "); p.Nombre       = Console.ReadLine()!;
            Console.Write("Descripción:   "); p.Descripcion  = Console.ReadLine()!;
            Console.Write("Categoría ID:  "); p.CategoriaID  = int.Parse(Console.ReadLine()!);
            Console.Write("Precio compra: "); p.PrecioCompra = decimal.Parse(Console.ReadLine()!);
            Console.Write("Precio venta:  "); p.PrecioVenta  = decimal.Parse(Console.ReadLine()!);
            Console.Write("Stock mínimo:  "); p.StockMinimo  = int.Parse(Console.ReadLine()!);

            try
            {
                int nuevoID = _repo.Insertar(p);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nProducto registrado con ID: {nuevoID}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError: {ex.Message}");
                Console.ResetColor();
            }

            Pausa();
        }

        private void RegistrarMovimiento(TipoMovimiento tipo)
        {
            Console.Clear();
            Console.WriteLine($"=== REGISTRAR {tipo} ===\n");

            Console.Write("ID del producto: "); 
            int id = int.Parse(Console.ReadLine()!);
            Console.Write("Cantidad:        "); 
            int cantidad = int.Parse(Console.ReadLine()!);
            Console.Write("Observación:     "); 
            string obs = Console.ReadLine()!;

            try
            {
                _repo.RegistrarMovimiento(id, tipo, cantidad, obs);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nMovimiento registrado correctamente.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError: {ex.Message}");
                Console.ResetColor();
            }

            Pausa();
        }

        private void ReporteBajoStock()
        {
            Console.Clear();
            Console.WriteLine("=== PRODUCTOS CON BAJO STOCK ===\n");
            var productos = _repo.ObtenerBajoStock();

            if (!productos.Any())
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Todos los productos tienen stock suficiente.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                foreach (var p in productos)
                    Console.WriteLine($"  ⚠ [{p.Codigo}] {p.Nombre} — Stock: {p.Stock} / Mínimo: {p.StockMinimo}");
                Console.ResetColor();
            }

            Pausa();
        }

        private void EliminarProducto()
        {
            Console.Clear();
            Console.WriteLine("=== ELIMINAR PRODUCTO ===\n");
            Console.Write("ID del producto a eliminar: ");
            int id = int.Parse(Console.ReadLine()!);

            _repo.Eliminar(id);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Producto eliminado (baja lógica).");
            Console.ResetColor();
            Pausa();
        }

        private static void Pausa()
        {
            Console.Write("\nPresiona ENTER para continuar...");
            Console.ReadLine();
        }
    }
}
