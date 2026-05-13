-- ============================================================
-- Base de Datos: InventarioDB
-- Proyecto: Sistema de Inventario
-- Materia: Bases de Datos II
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'InventarioDB')
    DROP DATABASE InventarioDB;
GO

CREATE DATABASE InventarioDB;
GO

USE InventarioDB;
GO

-- -------------------------------------------------------
-- Tabla: Categorias
-- -------------------------------------------------------
CREATE TABLE Categorias (
    CategoriaID   INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        NVARCHAR(50)  NOT NULL,
    Descripcion   NVARCHAR(200) NULL,
    FechaCreacion DATETIME      DEFAULT GETDATE()
);

-- -------------------------------------------------------
-- Tabla: Productos
-- -------------------------------------------------------
CREATE TABLE Productos (
    ProductoID    INT IDENTITY(1,1) PRIMARY KEY,
    Codigo        NVARCHAR(20)   NOT NULL UNIQUE,
    Nombre        NVARCHAR(100)  NOT NULL,
    Descripcion   NVARCHAR(300)  NULL,
    CategoriaID   INT            NOT NULL REFERENCES Categorias(CategoriaID),
    PrecioCompra  DECIMAL(10,2)  NOT NULL,
    PrecioVenta   DECIMAL(10,2)  NOT NULL,
    Stock         INT            NOT NULL DEFAULT 0,
    StockMinimo   INT            NOT NULL DEFAULT 5,
    Activo        BIT            NOT NULL DEFAULT 1,
    FechaCreacion DATETIME       DEFAULT GETDATE()
);

-- -------------------------------------------------------
-- Tabla: Movimientos de Inventario
-- -------------------------------------------------------
CREATE TABLE MovimientosInventario (
    MovimientoID  INT IDENTITY(1,1) PRIMARY KEY,
    ProductoID    INT           NOT NULL REFERENCES Productos(ProductoID),
    TipoMovimiento NVARCHAR(10) NOT NULL CHECK (TipoMovimiento IN ('ENTRADA','SALIDA')),
    Cantidad      INT           NOT NULL CHECK (Cantidad > 0),
    Observacion   NVARCHAR(200) NULL,
    FechaMovimiento DATETIME    DEFAULT GETDATE()
);
GO

-- -------------------------------------------------------
-- Procedimiento: Obtener todos los productos activos
-- -------------------------------------------------------
CREATE PROCEDURE sp_ObtenerProductos
AS
BEGIN
    SELECT p.ProductoID, p.Codigo, p.Nombre, c.Nombre AS Categoria,
           p.PrecioVenta, p.Stock, p.StockMinimo,
           CASE WHEN p.Stock <= p.StockMinimo THEN 'BAJO STOCK' ELSE 'OK' END AS EstadoStock
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaID = c.CategoriaID
    WHERE p.Activo = 1
    ORDER BY p.Nombre;
END
GO

-- -------------------------------------------------------
-- Procedimiento: Insertar producto
-- -------------------------------------------------------
CREATE PROCEDURE sp_InsertarProducto
    @Codigo       NVARCHAR(20),
    @Nombre       NVARCHAR(100),
    @Descripcion  NVARCHAR(300),
    @CategoriaID  INT,
    @PrecioCompra DECIMAL(10,2),
    @PrecioVenta  DECIMAL(10,2),
    @StockMinimo  INT
AS
BEGIN
    INSERT INTO Productos (Codigo, Nombre, Descripcion, CategoriaID, PrecioCompra, PrecioVenta, StockMinimo)
    VALUES (@Codigo, @Nombre, @Descripcion, @CategoriaID, @PrecioCompra, @PrecioVenta, @StockMinimo);
    
    SELECT SCOPE_IDENTITY() AS NuevoID;
END
GO

-- -------------------------------------------------------
-- Procedimiento: Registrar movimiento (entrada/salida)
-- -------------------------------------------------------
CREATE PROCEDURE sp_RegistrarMovimiento
    @ProductoID     INT,
    @TipoMovimiento NVARCHAR(10),
    @Cantidad       INT,
    @Observacion    NVARCHAR(200)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Verificar stock suficiente si es salida
        IF @TipoMovimiento = 'SALIDA'
        BEGIN
            DECLARE @StockActual INT;
            SELECT @StockActual = Stock FROM Productos WHERE ProductoID = @ProductoID;
            
            IF @StockActual < @Cantidad
                THROW 50001, 'Stock insuficiente para realizar la salida.', 1;
        END

        INSERT INTO MovimientosInventario (ProductoID, TipoMovimiento, Cantidad, Observacion)
        VALUES (@ProductoID, @TipoMovimiento, @Cantidad, @Observacion);

        UPDATE Productos
        SET Stock = CASE 
                        WHEN @TipoMovimiento = 'ENTRADA' THEN Stock + @Cantidad
                        ELSE Stock - @Cantidad
                    END
        WHERE ProductoID = @ProductoID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- -------------------------------------------------------
-- Procedimiento: Productos con bajo stock
-- -------------------------------------------------------
CREATE PROCEDURE sp_ProductosBajoStock
AS
BEGIN
    SELECT p.Codigo, p.Nombre, p.Stock, p.StockMinimo,
           (p.StockMinimo - p.Stock) AS FaltanUnidades
    FROM Productos p
    WHERE p.Stock <= p.StockMinimo AND p.Activo = 1
    ORDER BY (p.StockMinimo - p.Stock) DESC;
END
GO

-- -------------------------------------------------------
-- Datos de prueba
-- -------------------------------------------------------
INSERT INTO Categorias (Nombre, Descripcion) VALUES
('Electrónica',   'Dispositivos y componentes electrónicos'),
('Papelería',     'Artículos de oficina y escritorio'),
('Herramientas',  'Herramientas manuales y eléctricas');

INSERT INTO Productos (Codigo, Nombre, CategoriaID, PrecioCompra, PrecioVenta, Stock, StockMinimo) VALUES
('ELEC-001', 'Cable USB-C 1m',       1, 45.00,  89.00,  20, 5),
('ELEC-002', 'Memoria USB 32GB',     1, 80.00, 149.00,   3, 5),
('PAP-001',  'Cuaderno Profesional', 2, 18.00,  35.00,  50, 10),
('PAP-002',  'Pluma Punto Fino',     2,  3.50,   8.00,   2, 10),
('HERR-001', 'Desarmador de Cruz',   3, 25.00,  55.00,  15, 5);

PRINT 'Base de datos InventarioDB creada exitosamente.';
