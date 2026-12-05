/* =====================================================================
   BaseDatos.sql - ERP básico de almacén
   Crea la base de datos ErpAlmacen, sus tablas, restricciones y datos de prueba.
   Se puede ejecutar varias veces: no borra ni duplica datos existentes.
   Ejecutar en SSMS, Azure Data Studio o con sqlcmd:
       sqlcmd -S localhost -E -i BaseDatos.sql
   ===================================================================== */

IF DB_ID(N'ErpAlmacen') IS NULL
    CREATE DATABASE ErpAlmacen;
GO

USE ErpAlmacen;
GO

/* ---------------------------------------------------------- Proveedores */
IF OBJECT_ID(N'dbo.Proveedores', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Proveedores
    (
        Id       INT IDENTITY(1,1) NOT NULL,
        Nombre   NVARCHAR(100)     NOT NULL,
        Telefono NVARCHAR(20)      NOT NULL,
        Correo   NVARCHAR(100)     NOT NULL,
        CONSTRAINT PK_Proveedores PRIMARY KEY (Id),
        CONSTRAINT CK_Proveedores_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0),
        CONSTRAINT CK_Proveedores_Correo CHECK (Correo LIKE N'%_@_%._%')
    );
END
GO

/* ------------------------------------------------------------ Productos */
IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos
    (
        Id          INT IDENTITY(1,1) NOT NULL,
        Codigo      NVARCHAR(30)      NOT NULL,
        Nombre      NVARCHAR(100)     NOT NULL,
        Precio      DECIMAL(10,2)     NOT NULL,
        Existencias INT               NOT NULL CONSTRAINT DF_Productos_Existencias DEFAULT 0,
        ProveedorId INT               NULL,
        CONSTRAINT PK_Productos PRIMARY KEY (Id),
        CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
        CONSTRAINT CK_Productos_Codigo CHECK (LEN(LTRIM(RTRIM(Codigo))) > 0),
        CONSTRAINT CK_Productos_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0),
        CONSTRAINT CK_Productos_Precio CHECK (Precio >= 0),
        CONSTRAINT CK_Productos_Existencias CHECK (Existencias >= 0),
        CONSTRAINT FK_Productos_Proveedores FOREIGN KEY (ProveedorId)
            REFERENCES dbo.Proveedores (Id)   -- sin borrado en cascada: protege a los proveedores con productos
    );
END
GO

/* ---------------------------------------------------------- Movimientos */
IF OBJECT_ID(N'dbo.Movimientos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Movimientos
    (
        Id         INT IDENTITY(1,1) NOT NULL,
        ProductoId INT               NOT NULL,
        Tipo       NVARCHAR(10)      NOT NULL,
        Cantidad   INT               NOT NULL,
        Fecha      DATETIME2(0)      NOT NULL CONSTRAINT DF_Movimientos_Fecha DEFAULT SYSDATETIME(),
        CONSTRAINT PK_Movimientos PRIMARY KEY (Id),
        CONSTRAINT CK_Movimientos_Tipo CHECK (Tipo IN (N'ENTRADA', N'SALIDA')),
        CONSTRAINT CK_Movimientos_Cantidad CHECK (Cantidad > 0),
        CONSTRAINT FK_Movimientos_Productos FOREIGN KEY (ProductoId)
            REFERENCES dbo.Productos (Id)     -- sin borrado en cascada: el historial se conserva
    );

    CREATE INDEX IX_Movimientos_ProductoId ON dbo.Movimientos (ProductoId);
END
GO

/* --------------------------------------------------------- Datos de prueba
   Solo se insertan si las tablas están vacías. Los movimientos son coherentes
   con las existencias iniciales (entradas - salidas = existencias).        */
IF NOT EXISTS (SELECT 1 FROM dbo.Proveedores) AND NOT EXISTS (SELECT 1 FROM dbo.Productos)
BEGIN
    INSERT INTO dbo.Proveedores (Nombre, Telefono, Correo)
    VALUES (N'Ferretería del Norte',     N'8661234567', N'ventas@ferreteriadelnorte.com'),
           (N'Seguridad Industrial MX',  N'8667654321', N'contacto@seguridadmx.com'),
           (N'Empaques del Bajío',       N'4771112233', N'pedidos@empaquesbajio.com');

    INSERT INTO dbo.Productos (Codigo, Nombre, Precio, Existencias, ProveedorId)
    SELECT v.Codigo, v.Nombre, v.Precio, v.Existencias, pr.Id
    FROM (VALUES (N'TOR-001', N'Tornillo hexagonal 1/4"',    1.50, 150, N'Ferretería del Norte'),
                 (N'GUA-001', N'Guantes de seguridad',      45.00,   3, N'Seguridad Industrial MX'),
                 (N'CAS-001', N'Casco de seguridad',       120.00,   0, N'Seguridad Industrial MX'),
                 (N'CAJ-001', N'Caja de cartón 40x30',      12.50,  80, N'Empaques del Bajío'),
                 (N'CIN-001', N'Cinta adhesiva industrial', 28.00,  25, N'Empaques del Bajío'),
                 (N'MAR-001', N'Marcador permanente',       15.00,  10, NULL)
         ) AS v (Codigo, Nombre, Precio, Existencias, Proveedor)
    LEFT JOIN dbo.Proveedores pr ON pr.Nombre = v.Proveedor;

    INSERT INTO dbo.Movimientos (ProductoId, Tipo, Cantidad, Fecha)
    SELECT p.Id, v.Tipo, v.Cantidad, DATEADD(DAY, -v.DiasAtras, SYSDATETIME())
    FROM (VALUES (N'TOR-001', N'ENTRADA', 200, 10),
                 (N'TOR-001', N'SALIDA',   50,  4),
                 (N'GUA-001', N'ENTRADA',  10,  9),
                 (N'GUA-001', N'SALIDA',    7,  3),
                 (N'CAS-001', N'ENTRADA',   5,  8),
                 (N'CAS-001', N'SALIDA',    5,  2),
                 (N'CAJ-001', N'ENTRADA', 100,  7),
                 (N'CAJ-001', N'SALIDA',   20,  1),
                 (N'CIN-001', N'ENTRADA',  30,  6),
                 (N'CIN-001', N'SALIDA',    5,  1),
                 (N'MAR-001', N'ENTRADA',  10,  5)
         ) AS v (Codigo, Tipo, Cantidad, DiasAtras)
    JOIN dbo.Productos p ON p.Codigo = v.Codigo;
END
GO

/* Verificación rápida (opcional) */
SELECT (SELECT COUNT(*) FROM dbo.Proveedores)  AS Proveedores,
       (SELECT COUNT(*) FROM dbo.Productos)    AS Productos,
       (SELECT COUNT(*) FROM dbo.Movimientos)  AS Movimientos;
GO
