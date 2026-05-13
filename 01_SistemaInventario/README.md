# 📦 Sistema de Inventario - C# + SQL Server

Proyecto universitario desarrollado para la materia **Bases de Datos II**.  
Aplicación de consola en C# que permite gestionar el inventario de una tienda usando SQL Server como motor de base de datos.

## 🎯 Funcionalidades

- Registrar, editar y eliminar productos
- Consultar stock disponible
- Registrar entradas y salidas de inventario
- Generar reporte de productos con bajo stock
- Búsqueda de productos por nombre o categoría

## 🛠️ Tecnologías

- C# (.NET 6)
- SQL Server 2019 / LocalDB
- ADO.NET (SqlConnection, SqlCommand, SqlDataReader)

## 🗃️ Base de Datos

Ejecutar el script `database/inventario_db.sql` en SQL Server Management Studio o Azure Data Studio antes de correr la aplicación.

## ⚙️ Configuración

En `Data/DatabaseConfig.cs` cambiar la cadena de conexión según tu entorno:

```csharp
public static string ConnectionString = 
    "Server=localhost;Database=InventarioDB;Trusted_Connection=True;";
```

## 🚀 Cómo ejecutar

```bash
git clone https://github.com/tu-usuario/SistemaInventario
cd SistemaInventario
dotnet run
```

## 📁 Estructura del proyecto

```
01_SistemaInventario/
├── Models/
│   ├── Producto.cs
│   └── MovimientoInventario.cs
├── Data/
│   ├── DatabaseConfig.cs
│   └── ProductoRepository.cs
├── UI/
│   └── Menu.cs
├── database/
│   └── inventario_db.sql
└── Program.cs
```

## 📚 Aprendizajes

- Conexión a base de datos con ADO.NET
- Uso de procedimientos almacenados
- Patrón Repository para separar lógica de acceso a datos
- Manejo de excepciones en operaciones de BD
