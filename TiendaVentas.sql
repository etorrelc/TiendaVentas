-- =============================================
-- Script de creación de base de datos: TiendaVentas
-- Para proyecto académico C# + WPF + ADO.NET (AUTOSERVICIO + IMAGENES)
-- =============================================

USE master;
GO

-- Eliminar base de datos si existe
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'TiendaVentas')
    ALTER DATABASE TiendaVentas SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'TiendaVentas')
    DROP DATABASE TiendaVentas;
GO

-- Crear base de datos
CREATE DATABASE TiendaVentas;
GO

USE TiendaVentas;
GO

-- =============================================
-- TABLA: Categorias
-- =============================================
CREATE TABLE Categorias (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL
);
GO

-- =============================================
-- TABLA: Productos (MODIFICADA CON RUTA DE IMAGEN)
-- =============================================
CREATE TABLE Productos (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    Codigo VARCHAR(30) UNIQUE NOT NULL,
    Nombre VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(300),
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    IdCategoria INT NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,
    RutaImagen VARCHAR(255) NULL, -- Nueva columna para la ruta de la foto
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria)
);
GO

-- =============================================
-- TABLA: Clientes 
-- =============================================
CREATE TABLE Clientes (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    DNI VARCHAR(20) UNIQUE NOT NULL,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Telefono VARCHAR(20),
    Direccion VARCHAR(200),
    Clave VARCHAR(100) NOT NULL DEFAULT '123456' 
);
GO

-- =============================================
-- TABLA: Usuarios (Administradores)
-- =============================================
CREATE TABLE Usuarios (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Usuario VARCHAR(50) UNIQUE NOT NULL,
    Clave VARCHAR(100) NOT NULL,
    NombreCompleto VARCHAR(150),
    Estado BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- TABLA: Ventas
-- =============================================
CREATE TABLE Ventas (
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT NOT NULL,
    IdUsuario INT NOT NULL,
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    Total DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_Ventas_Clientes FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente),
    CONSTRAINT FK_Ventas_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO

-- =============================================
-- TABLA: DetalleVenta
-- =============================================
CREATE TABLE DetalleVenta (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta INT NOT NULL,
    IdProducto INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_DetalleVenta_Ventas FOREIGN KEY (IdVenta) REFERENCES Ventas(IdVenta),
    CONSTRAINT FK_DetalleVenta_Productos FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto)
);
GO

-- =============================================
-- DATOS DE PRUEBA: Categorias
-- =============================================
INSERT INTO Categorias (Nombre) VALUES
('Herramientas'),
('Construccion'),
('Electricidad'),
('Pinturas'),
('Jardin'),
('Plomeria'),
('Iluminacion'),
('Seguridad');
GO

-- =============================================
-- DATOS DE PRUEBA: Productos (ACTUALIZADOS CON RUTAS)
-- =============================================
INSERT INTO Productos (Codigo, Nombre, Descripcion, Precio, Stock, IdCategoria, Estado, RutaImagen) VALUES
('MAR-001', 'Martillo Profesional', 'Martillo de acero templado con mango ergonomico', 45.90, 150, 1, 1, '/images/herramientas/martillo.jpg'),
('TAL-002', 'Taladro Percutor 500W', 'Taladro percutor profesional 500W con maletin', 189.90, 45, 1, 1, '/images/herramientas/taladro.jpg'),
('SIE-003', 'Sierra Circular', 'Sierra circular 1200W para madera y metal', 245.00, 30, 1, 1, '/images/herramientas/sierra.jpg'),
('CEM-004', 'Cemento Portland 42.5kg', 'Cemento Portland de alta resistencia', 28.50, 500, 2, 1, '/images/construccion/cemento.jpg'),
('LAD-005', 'Ladrillo King Kong 1000 und', 'Ladrillo king kong de primera calidad', 350.00, 200, 2, 1, '/images/construccion/ladrillo.jpg'),
('ARE-006', 'Arena Fina 1m3', 'Arena fina lavada para construccion', 45.00, 100, 2, 1, '/images/construccion/arena.jpg'),
('CAB-007', 'Cable Electrico 2.5mm 100m', 'Cable electrico calibre 2.5mm rollo 100m', 85.00, 80, 3, 1, '/images/electricidad/cable.jpg'),
('TOM-008', 'Tomacorriente Doble', 'Tomacorriente doble con tierra fisica', 12.50, 300, 3, 1, '/images/electricidad/tomacorriente.jpg'),
('INT-009', 'Interruptor Simple', 'Interruptor simple blanco', 5.50, 500, 3, 1, '/images/electricidad/interruptor.jpg'),
('PIN-010', 'Pintura Latex Blanco 5G', 'Pintura latex interior blanco 5 galones', 95.00, 60, 4, 1, '/images/pinturas/pintura.jpg'),
('BRO-011', 'Brocha 3 pulgadas', 'Brocha profesional para pintura', 8.90, 200, 4, 1, '/images/pinturas/brocha.jpg'),
('ROD-012', 'Rodillo de Lana 9 pulgadas', 'Rodillo de lana para pintura con mango', 15.00, 150, 4, 1, '/images/pinturas/rodillo.jpg'),
('COR-013', 'Cortadora de Cesped', 'Cortadora de cesped a gasolina 4HP', 850.00, 25, 5, 1, '/images/jardin/cortadora.jpg'),
('MAN-014', 'Manguera Jardin 30m', 'Manguera para jardin 30 metros con accesorios', 65.00, 70, 5, 1, '/images/jardin/manguera.jpg'),
('PAL-015', 'Pala Jardin', 'Pala de jardin con mango de madera', 22.00, 120, 5, 1, '/images/jardin/pala.jpg'),
('TUB-016', 'Tubo PVC 4" 3m', 'Tubo PVC sanitario 4 pulgadas 3 metros', 18.50, 400, 6, 1, '/images/plomeria/tubo.jpg'),
('GRF-017', 'Grifo Lavadero', 'Grifo monomando para lavadero', 55.00, 90, 6, 1, '/images/plomeria/grifo.jpg'),
('UNI-018', 'Uniones PVC 4" Pack 10', 'Pack de 10 uniones PVC 4 pulgadas', 25.00, 150, 6, 1, '/images/plomeria/uniones.jpg'),
('FOC-019', 'Foco LED 15W', 'Foco LED 15W luz blanca', 12.00, 500, 7, 1, '/images/iluminacion/foco.jpg'),
('PRO-020', 'Proyector LED 50W', 'Proyector LED exterior 50W', 85.00, 100, 7, 1, '/images/iluminacion/proyector.jpg'),
('CAM-021', 'Camara Seguridad WiFi', 'Camara de seguridad WiFi 1080p', 120.00, 60, 8, 1, '/images/seguridad/camara.jpg'),
('SEN-022', 'Sensor Movimiento', 'Sensor de movimiento para alarmas', 35.00, 150, 8, 1, '/images/seguridad/sensor.jpg');
GO

-- =============================================
-- DATOS DE PRUEBA: Clientes
-- =============================================
INSERT INTO Clientes (DNI, Nombres, Apellidos, Telefono, Direccion, Clave) VALUES
('45678901', 'Juan Carlos', 'Perez Rodriguez', '987654321', 'Av. Los Incas 123, Lima', '123456'),
('45678902', 'Maria Elena', 'Gonzales Silva', '987654322', 'Calle Los Pinos 456, Arequipa', '123456'),
('45678903', 'Luis Alberto', 'Martinez Flores', '987654323', 'Jr. Bolognesi 789, Trujillo', '123456'),
('45678904', 'Ana Sofia', 'Lopez Ramirez', '987654324', 'Av. Grau 321, Piura', '123456'),
('45678905', 'Roberto Carlos', 'Diaz Torres', '987654325', 'Calle Moquegua 654, Cusco', '123456'),
('45678906', 'Carmen Rosa', 'Sanchez Mendoza', '987654326', 'Av. Arequipa 987, Chiclayo', '123456'),
('45678907', 'Fernando Jose', 'Ruiz Castillo', '987654327', 'Jr. Junin 147, Huancayo', '123456'),
('45678908', 'Patricia Lucia', 'Vargas Ortega', '987654328', 'Calle Puno 258, Tacna', '123456'),
('45678909', 'Miguel Angel', 'Castro Herrera', '987654329', 'Av. Bolivar 369, Iquitos', '123456'),
('45678910', 'Rosa Maria', 'Flores Gutierrez', '987654330', 'Jr. Lima 741, Pucallpa', '123456'),
('75849302', 'Erick', 'Briceño Lopez', '999888777', 'Av. Principal 123', 'carlos123'),
('75849303', 'Lucia', 'Fernandez Lopez', '999888778', 'Calle Los Pinos 456', 'lucia123'),
('75849304', 'Miguel', 'Torres Garcia', '999888779', 'Jr. Bolognesi 789', 'miguel123');
GO

-- =============================================
-- DATOS DE PRUEBA: Usuarios
-- =============================================
INSERT INTO Usuarios (Usuario, Clave, NombreCompleto, Estado) VALUES
('admin', 'admin123', 'Administrador Principal', 1),
('vendedor1', 'vendedor123', 'Juan Perez', 1),
('vendedor2', 'vendedor123', 'Maria Gonzales', 1);
GO

-- =============================================
-- PROCEDIMIENTOS ALMACENADOS (ACTUALIZADOS)
-- =============================================

-- Listar productos
CREATE PROCEDURE sp_ListarProductos
AS
BEGIN
    SELECT p.IdProducto, p.Codigo, p.Nombre, p.Descripcion, p.Precio, p.Stock, 
           p.IdCategoria, c.Nombre AS Categoria, p.Estado, p.RutaImagen
    FROM Productos p
    INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
    ORDER BY p.Nombre;
END
GO

-- Buscar productos por nombre o codigo
CREATE PROCEDURE sp_BuscarProductos
    @Busqueda VARCHAR(100)
AS
BEGIN
    SELECT p.IdProducto, p.Codigo, p.Nombre, p.Descripcion, p.Precio, p.Stock, 
           p.IdCategoria, c.Nombre AS Categoria, p.Estado, p.RutaImagen
    FROM Productos p
    INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
    WHERE p.Nombre LIKE '%' + @Busqueda + '%' 
       OR p.Codigo LIKE '%' + @Busqueda + '%'
    ORDER BY p.Nombre;
END
GO

-- Obtener producto por codigo
CREATE PROCEDURE sp_ObtenerProductoPorCodigo
    @Codigo VARCHAR(30)
AS
BEGIN
    SELECT p.IdProducto, p.Codigo, p.Nombre, p.Descripcion, p.Precio, p.Stock, 
           p.IdCategoria, c.Nombre AS Categoria, p.Estado, p.RutaImagen
    FROM Productos p
    INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
    WHERE p.Codigo = @Codigo;
END
GO

-- Insertar producto (ACTUALIZADO)
CREATE PROCEDURE sp_InsertarProducto
    @Codigo VARCHAR(30),
    @Nombre VARCHAR(150),
    @Descripcion VARCHAR(300),
    @Precio DECIMAL(10,2),
    @Stock INT,
    @IdCategoria INT,
    @RutaImagen VARCHAR(255) = NULL
AS
BEGIN
    INSERT INTO Productos (Codigo, Nombre, Descripcion, Precio, Stock, IdCategoria, Estado, RutaImagen)
    VALUES (@Codigo, @Nombre, @Descripcion, @Precio, @Stock, @IdCategoria, 1, @RutaImagen);
END
GO

-- Actualizar producto (ACTUALIZADO)
CREATE PROCEDURE sp_ActualizarProducto
    @IdProducto INT,
    @Codigo VARCHAR(30),
    @Nombre VARCHAR(150),
    @Descripcion VARCHAR(300),
    @Precio DECIMAL(10,2),
    @Stock INT,
    @IdCategoria INT,
    @RutaImagen VARCHAR(255) = NULL
AS
BEGIN
    UPDATE Productos
    SET Codigo = @Codigo,
        Nombre = @Nombre,
        Descripcion = @Descripcion,
        Precio = @Precio,
        Stock = @Stock,
        IdCategoria = @IdCategoria,
        RutaImagen = @RutaImagen
    WHERE IdProducto = @IdProducto;
END
GO

-- Desactivar producto
CREATE PROCEDURE sp_DesactivarProducto
    @IdProducto INT
AS
BEGIN
    UPDATE Productos
    SET Estado = 0
    WHERE IdProducto = @IdProducto;
END
GO

-- Listar categorias
CREATE PROCEDURE sp_ListarCategorias
AS
BEGIN
    SELECT IdCategoria, Nombre
    FROM Categorias
    ORDER BY Nombre;
END
GO

-- Listar clientes
CREATE PROCEDURE sp_ListarClientes
AS
BEGIN
    SELECT IdCliente, DNI, Nombres, Apellidos, Telefono, Direccion
    FROM Clientes
    ORDER BY Apellidos, Nombres;
END
GO

-- Buscar cliente por DNI
CREATE PROCEDURE sp_BuscarClientePorDNI
    @DNI VARCHAR(20)
AS
BEGIN
    SELECT IdCliente, DNI, Nombres, Apellidos, Telefono, Direccion
    FROM Clientes
    WHERE DNI LIKE '%' + @DNI + '%';
END
GO

-- Insertar cliente
CREATE PROCEDURE sp_InsertarCliente
    @DNI VARCHAR(20),
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Telefono VARCHAR(20),
    @Direccion VARCHAR(200)
AS
BEGIN
    INSERT INTO Clientes (DNI, Nombres, Apellidos, Telefono, Direccion)
    VALUES (@DNI, @Nombres, @Apellidos, @Telefono, @Direccion);
END
GO

-- Actualizar cliente
CREATE PROCEDURE sp_ActualizarCliente
    @IdCliente INT,
    @DNI VARCHAR(20),
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @Telefono VARCHAR(20),
    @Direccion VARCHAR(200)
AS
BEGIN
    UPDATE Clientes
    SET DNI = @DNI,
        Nombres = @Nombres,
        Apellidos = @Apellidos,
        Telefono = @Telefono,
        Direccion = @Direccion
    WHERE IdCliente = @IdCliente;
END
GO

-- Validar usuario (login administrador)
CREATE PROCEDURE sp_ValidarUsuario
    @Usuario VARCHAR(50),
    @Clave VARCHAR(100)
AS
BEGIN
    SELECT IdUsuario, Usuario, NombreCompleto, Estado
    FROM Usuarios
    WHERE Usuario = @Usuario AND Clave = @Clave AND Estado = 1;
END
GO

-- Validar cliente (NUEVO PROCEDIMIENTO PARA AUTOSERVICIO)
CREATE PROCEDURE sp_ValidarCliente
    @DNI VARCHAR(20),
    @Clave VARCHAR(100)
AS
BEGIN
    SELECT IdCliente, DNI, Nombres, Apellidos, Telefono, Direccion
    FROM Clientes
    WHERE DNI = @DNI AND Clave = @Clave;
END
GO

-- Registrar venta (con transaccion)
CREATE PROCEDURE sp_RegistrarVenta
    @IdCliente INT,
    @IdUsuario INT,
    @Total DECIMAL(10,2),
    @DetalleVenta XML
AS
BEGIN
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Insertar venta
        DECLARE @IdVenta INT;
        
        INSERT INTO Ventas (IdCliente, IdUsuario, Fecha, Total)
        VALUES (@IdCliente, @IdUsuario, GETDATE(), @Total);
        
        SET @IdVenta = SCOPE_IDENTITY();
        
        -- Insertar detalle de venta
        INSERT INTO DetalleVenta (IdVenta, IdProducto, Cantidad, PrecioUnitario, Subtotal)
        SELECT 
            @IdVenta,
            T.c.value('(IdProducto)[1]', 'INT'),
            T.c.value('(Cantidad)[1]', 'INT'),
            T.c.value('(PrecioUnitario)[1]', 'DECIMAL(10,2)'),
            T.c.value('(Subtotal)[1]', 'DECIMAL(10,2)')
        FROM @DetalleVenta.nodes('/Detalle/Item') AS T(c);
        
        -- Actualizar stock
        UPDATE p
        SET p.Stock = p.Stock - dv.Cantidad
        FROM Productos p
        INNER JOIN DetalleVenta dv ON p.IdProducto = dv.IdProducto
        WHERE dv.IdVenta = @IdVenta;
        
        COMMIT TRANSACTION;
        
        SELECT @IdVenta AS IdVenta;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END
GO

-- Obtener detalle de venta
CREATE PROCEDURE sp_ObtenerDetalleVenta
    @IdVenta INT
AS
BEGIN
    SELECT dv.IdDetalle, dv.IdProducto, p.Nombre AS Producto, 
           dv.Cantidad, dv.PrecioUnitario, dv.Subtotal
    FROM DetalleVenta dv
    INNER JOIN Productos p ON dv.IdProducto = p.IdProducto
    WHERE dv.IdVenta = @IdVenta;
END
GO

-- Actualizar stock de producto
CREATE PROCEDURE sp_ActualizarStock
    @IdProducto INT,
    @Cantidad INT
AS
BEGIN
    UPDATE Productos
    SET Stock = Stock - @Cantidad
    WHERE IdProducto = @IdProducto AND Stock >= @Cantidad;
END
GO

-- Obtener estadisticas para dashboard
CREATE PROCEDURE sp_ObtenerEstadisticas
AS
BEGIN
    -- Total de productos
    SELECT COUNT(*) AS TotalProductos FROM Productos WHERE Estado = 1;
    
    -- Productos con bajo stock (menos de 50)
    SELECT COUNT(*) AS ProductosBajoStock FROM Productos WHERE Stock < 50 AND Estado = 1;
    
    -- Cantidad de clientes
    SELECT COUNT(*) AS TotalClientes FROM Clientes;
    
    -- Ventas realizadas
    SELECT COUNT(*) AS TotalVentas FROM Ventas;
    
    -- Total vendido
    SELECT ISNULL(SUM(Total), 0) AS TotalVendido FROM Ventas;
END
GO

-- Listar ventas
CREATE PROCEDURE sp_ListarVentas
AS
BEGIN
    SELECT v.IdVenta, v.Fecha, c.Nombres + ' ' + c.Apellidos AS Cliente,
           u.NombreCompleto AS Vendedor, v.Total
    FROM Ventas v
    INNER JOIN Clientes c ON v.IdCliente = c.IdCliente
    INNER JOIN Usuarios u ON v.IdUsuario = u.IdUsuario
    ORDER BY v.Fecha DESC;
END
GO

PRINT 'Base de datos TiendaVentas modificada con RutaImagen exitosamente!';
GO

USE TiendaVentas
SELECT * FROM dbo.Ventas