-- AutoFix Pro. Instalar una vez en una base de desarrollo vacía.
-- Desde la raíz del repositorio, para LocalDB y autenticación de Windows:
-- sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -d master -Q "IF DB_ID(N'TallerMecanicoDB') IS NULL CREATE DATABASE [TallerMecanicoDB];"
-- sqlcmd -S "(localdb)\MSSQLLocalDB" -E -b -f 65001 -d TallerMecanicoDB -i database\schema.sql
-- En SQL Server Express se puede usar -S ".\SQLEXPRESS".
-- Para una base restaurada desde .bak se necesita una migración de su esquema.
-- Fechas DATETIME2 en hora local del servidor. Los datos iniciales son ficticios.

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF DB_ID() <= 4
    THROW 50001, N'Selecciona una base de desarrollo de usuario antes de ejecutar el esquema.', 1;

IF EXISTS (
    SELECT 1
    FROM sys.objects
    WHERE schema_id = SCHEMA_ID(N'dbo')
      AND name IN (
        N'Clientes', N'Vehiculos', N'OrdenesServicio', N'Inventario', N'CatalogoMantenimiento',
        N'SistemasAutomotrices', N'TiposFalla', N'OrdenFallas', N'OrdenManoObra',
        N'OrdenRefacciones', N'MantenimientosRealizados'
      )
)
    THROW 50002, N'El esquema requiere una base sin tablas de AutoFix Pro. Conserva la base existente y usa una migración.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    CREATE TABLE dbo.Clientes (
        ClienteID INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL CHECK (LEN(LTRIM(Nombre)) > 0),
        Apellido NVARCHAR(100) NULL,
        Telefono NVARCHAR(30) NOT NULL CHECK (LEN(LTRIM(Telefono)) > 0),
        Correo NVARCHAR(254) NULL,
        Direccion NVARCHAR(300) NULL
    );

    CREATE TABLE dbo.Vehiculos (
        VehiculoID INT IDENTITY(1,1) PRIMARY KEY,
        ClienteID INT NOT NULL REFERENCES dbo.Clientes (ClienteID),
        Placa NVARCHAR(20) NOT NULL CHECK (LEN(LTRIM(Placa)) > 0),
        Marca NVARCHAR(100) NOT NULL CHECK (LEN(LTRIM(Marca)) > 0),
        Modelo NVARCHAR(100) NULL,
        Anio INT NOT NULL CHECK (Anio BETWEEN 1 AND 9999),
        Color NVARCHAR(60) NULL,
        VIN NVARCHAR(32) NULL,
        CONSTRAINT UQ_Vehiculos_Placa UNIQUE (Placa)
    );

    -- El registro exprés actual admite VIN vacío.
    CREATE UNIQUE INDEX UX_Vehiculos_VIN ON dbo.Vehiculos (VIN)
        WHERE VIN IS NOT NULL AND VIN <> N'';
    CREATE INDEX IX_Vehiculos_Cliente ON dbo.Vehiculos (ClienteID);

    CREATE TABLE dbo.OrdenesServicio (
        OrdenID INT IDENTITY(1,1) PRIMARY KEY,
        VehiculoID INT NOT NULL REFERENCES dbo.Vehiculos (VehiculoID),
        KilometrajeEntrada INT NOT NULL CHECK (KilometrajeEntrada >= 0),
        FallaReportada NVARCHAR(1000) NOT NULL CHECK (LEN(LTRIM(FallaReportada)) > 0),
        DiagnosticoTecnico NVARCHAR(2000) NULL,
        Estado NVARCHAR(24) NOT NULL CONSTRAINT DF_OrdenesServicio_Estado DEFAULT (N'Recibido'),
        FechaEntrada DATETIME2(0) NOT NULL CONSTRAINT DF_OrdenesServicio_FechaEntrada DEFAULT (SYSDATETIME()),
        FechaEntrega DATETIME2(0) NULL,
        CONSTRAINT CK_OrdenesServicio_Estado CHECK (Estado IN (
            N'Recibido', N'En Diagnóstico', N'En Reparación', N'Listo para Entrega', N'Entregado'
        )),
        CONSTRAINT CK_OrdenesServicio_FechaEntrega CHECK (
            (Estado = N'Entregado' AND FechaEntrega IS NOT NULL AND FechaEntrega >= FechaEntrada)
            OR (Estado <> N'Entregado' AND FechaEntrega IS NULL)
        )
    );

    CREATE INDEX IX_OrdenesServicio_Vehiculo_Fecha ON dbo.OrdenesServicio (VehiculoID, FechaEntrada DESC);
    CREATE INDEX IX_OrdenesServicio_Fecha ON dbo.OrdenesServicio (FechaEntrada DESC);

    CREATE TABLE dbo.Inventario (
        RefaccionID INT IDENTITY(1,1) PRIMARY KEY,
        CodigoRefaccion NVARCHAR(50) NOT NULL CHECK (LEN(LTRIM(CodigoRefaccion)) > 0),
        Nombre NVARCHAR(160) NOT NULL CHECK (LEN(LTRIM(Nombre)) > 0),
        Categoria NVARCHAR(80) NOT NULL CONSTRAINT DF_Inventario_Categoria DEFAULT (N'Motor y Afinación'),
        StockActual INT NOT NULL CHECK (StockActual >= 0),
        PrecioCompra DECIMAL(12,2) NOT NULL CHECK (PrecioCompra >= 0),
        PrecioVenta DECIMAL(12,2) NOT NULL CHECK (PrecioVenta >= 0),
        Ubicacion NVARCHAR(120) NULL,
        CONSTRAINT UQ_Inventario_CodigoRefaccion UNIQUE (CodigoRefaccion)
    );

    CREATE TABLE dbo.CatalogoMantenimiento (
        MantenimientoID INT IDENTITY(1,1) PRIMARY KEY,
        Marca NVARCHAR(100) NOT NULL CHECK (LEN(LTRIM(Marca)) > 0),
        Modelo NVARCHAR(100) NOT NULL CHECK (LEN(LTRIM(Modelo)) > 0),
        KilometrajeIntervalo INT NOT NULL CHECK (KilometrajeIntervalo > 0),
        ServicioSugerido NVARCHAR(200) NOT NULL CHECK (LEN(LTRIM(ServicioSugerido)) > 0),
        RefaccionesRequeridas NVARCHAR(1000) NOT NULL CHECK (LEN(LTRIM(RefaccionesRequeridas)) > 0)
    );

    CREATE INDEX IX_CatalogoMantenimiento_Marca_Modelo_Intervalo
        ON dbo.CatalogoMantenimiento (Marca, Modelo, KilometrajeIntervalo DESC);

    CREATE TABLE dbo.SistemasAutomotrices (
        SistemaID INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL UNIQUE CHECK (LEN(LTRIM(Nombre)) > 0)
    );

    CREATE TABLE dbo.TiposFalla (
        TipoFallaID INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL UNIQUE CHECK (LEN(LTRIM(Nombre)) > 0)
    );

    -- Una fila representa una falla confirmada. La falla reportada queda en la orden.
    CREATE TABLE dbo.OrdenFallas (
        OrdenFallaID INT IDENTITY(1,1) PRIMARY KEY,
        OrdenID INT NOT NULL REFERENCES dbo.OrdenesServicio (OrdenID),
        SistemaID INT NOT NULL REFERENCES dbo.SistemasAutomotrices (SistemaID),
        TipoFallaID INT NOT NULL REFERENCES dbo.TiposFalla (TipoFallaID),
        Componente NVARCHAR(160) NOT NULL CHECK (LEN(LTRIM(Componente)) > 0),
        Descripcion NVARCHAR(1000) NULL,
        CONSTRAINT UQ_OrdenFallas_Orden_Falla UNIQUE (OrdenID, OrdenFallaID)
    );

    -- OrdenFallaID es opcional para trabajos o piezas generales.
    -- La clave compuesta impide atribuir un costo a la falla de otra orden.
    CREATE TABLE dbo.OrdenManoObra (
        OrdenManoObraID INT IDENTITY(1,1) PRIMARY KEY,
        OrdenID INT NOT NULL REFERENCES dbo.OrdenesServicio (OrdenID),
        OrdenFallaID INT NULL,
        Descripcion NVARCHAR(300) NOT NULL CHECK (LEN(LTRIM(Descripcion)) > 0),
        Costo DECIMAL(12,2) NOT NULL CHECK (Costo >= 0),
        CONSTRAINT FK_OrdenManoObra_OrdenFalla FOREIGN KEY (OrdenID, OrdenFallaID)
            REFERENCES dbo.OrdenFallas (OrdenID, OrdenFallaID)
    );

    CREATE TABLE dbo.OrdenRefacciones (
        OrdenRefaccionID INT IDENTITY(1,1) PRIMARY KEY,
        OrdenID INT NOT NULL REFERENCES dbo.OrdenesServicio (OrdenID),
        OrdenFallaID INT NULL,
        RefaccionID INT NOT NULL REFERENCES dbo.Inventario (RefaccionID),
        Cantidad INT NOT NULL CHECK (Cantidad > 0),
        PrecioUnitario DECIMAL(12,2) NOT NULL CHECK (PrecioUnitario >= 0),
        CONSTRAINT FK_OrdenRefacciones_OrdenFalla FOREIGN KEY (OrdenID, OrdenFallaID)
            REFERENCES dbo.OrdenFallas (OrdenID, OrdenFallaID)
    );

    -- El vehículo del historial se obtiene por OrdenesServicio.VehiculoID.
    CREATE TABLE dbo.MantenimientosRealizados (
        MantenimientoRealizadoID INT IDENTITY(1,1) PRIMARY KEY,
        OrdenID INT NOT NULL REFERENCES dbo.OrdenesServicio (OrdenID),
        MantenimientoID INT NOT NULL REFERENCES dbo.CatalogoMantenimiento (MantenimientoID),
        FechaServicio DATETIME2(0) NOT NULL CONSTRAINT DF_MantenimientosRealizados_Fecha DEFAULT (SYSDATETIME()),
        KilometrajeServicio INT NOT NULL CHECK (KilometrajeServicio >= 0),
        CONSTRAINT UQ_MantenimientosRealizados_Orden_Regla UNIQUE (OrdenID, MantenimientoID)
    );

    CREATE INDEX IX_OrdenFallas_Sistema_Tipo ON dbo.OrdenFallas (SistemaID, TipoFallaID);
    CREATE INDEX IX_OrdenManoObra_Orden_Falla ON dbo.OrdenManoObra (OrdenID, OrdenFallaID);
    CREATE INDEX IX_OrdenRefacciones_Orden_Falla ON dbo.OrdenRefacciones (OrdenID, OrdenFallaID);
    CREATE INDEX IX_OrdenRefacciones_Refaccion ON dbo.OrdenRefacciones (RefaccionID);
    CREATE INDEX IX_MantenimientosRealizados_Regla_Fecha
        ON dbo.MantenimientosRealizados (MantenimientoID, FechaServicio DESC);

    DECLARE @Hoy DATETIME2(0) = CONVERT(DATE, SYSDATETIME());

    INSERT INTO dbo.Clientes (Nombre, Apellido, Telefono) VALUES (N'Cliente', N'Demo Uno', N'0000000001');
    DECLARE @ClienteUno INT = CONVERT(INT, SCOPE_IDENTITY());
    INSERT INTO dbo.Clientes (Nombre, Telefono) VALUES (N'Cliente Demo Dos', N'0000000002');
    DECLARE @ClienteDos INT = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO dbo.Vehiculos (ClienteID, Placa, Marca, Modelo, Anio) VALUES
        (@ClienteUno, N'DEMO-001', N'Toyota', N'Corolla', 2020),
        (@ClienteDos, N'DEMO-002', N'Nissan', N'Versa', 2021),
        (@ClienteUno, N'DEMO-003', N'Toyota', N'Corolla', 2019);

    DECLARE @Toyota INT = (SELECT VehiculoID FROM dbo.Vehiculos WHERE Placa = N'DEMO-001');
    DECLARE @Nissan INT = (SELECT VehiculoID FROM dbo.Vehiculos WHERE Placa = N'DEMO-002');
    DECLARE @ToyotaSinHistorial INT = (SELECT VehiculoID FROM dbo.Vehiculos WHERE Placa = N'DEMO-003');

    INSERT INTO dbo.CatalogoMantenimiento (Marca, Modelo, KilometrajeIntervalo, ServicioSugerido, RefaccionesRequeridas)
    VALUES (N'Toyota', N'Corolla', 10000, N'Revisar sistema de enfriamiento', N'Manguera y refrigerante');
    DECLARE @ReglaToyota INT = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO dbo.CatalogoMantenimiento (Marca, Modelo, KilometrajeIntervalo, ServicioSugerido, RefaccionesRequeridas)
    VALUES (N'Toyota', N'Corolla', 20000, N'Inspeccionar frenos', N'Según inspección');

    INSERT INTO dbo.CatalogoMantenimiento (Marca, Modelo, KilometrajeIntervalo, ServicioSugerido, RefaccionesRequeridas)
    VALUES (N'Nissan', N'Versa', 10000, N'Revisar sistema de enfriamiento', N'Manguera y refrigerante');
    DECLARE @ReglaNissan INT = CONVERT(INT, SCOPE_IDENTITY());

    -- El stock inicial de demo representa las existencias después de las órdenes históricas.
    INSERT INTO dbo.Inventario (CodigoRefaccion, Nombre, Categoria, StockActual, PrecioCompra, PrecioVenta, Ubicacion) VALUES
        (N'DEMO-MANG', N'Manguera del radiador', N'Sistema de Enfriamiento', 8, 250.00, 350.00, N'A1'),
        (N'DEMO-TERM', N'Terminal de batería', N'Sistema Eléctrico', 18, 32.00, 50.00, N'A2');

    DECLARE @Manguera INT = (SELECT RefaccionID FROM dbo.Inventario WHERE CodigoRefaccion = N'DEMO-MANG');
    DECLARE @Terminal INT = (SELECT RefaccionID FROM dbo.Inventario WHERE CodigoRefaccion = N'DEMO-TERM');

    INSERT INTO dbo.SistemasAutomotrices (Nombre)
    VALUES (N'Enfriamiento'), (N'Eléctrico'), (N'Tren Motriz'), (N'Frenos'), (N'Interiores');

    INSERT INTO dbo.TiposFalla (Nombre)
    VALUES (N'Fuga'), (N'Conexión defectuosa'), (N'Desgaste'), (N'Obstrucción');

    DECLARE @Enfriamiento INT = (SELECT SistemaID FROM dbo.SistemasAutomotrices WHERE Nombre = N'Enfriamiento');
    DECLARE @Electrico INT = (SELECT SistemaID FROM dbo.SistemasAutomotrices WHERE Nombre = N'Eléctrico');
    DECLARE @Fuga INT = (SELECT TipoFallaID FROM dbo.TiposFalla WHERE Nombre = N'Fuga');
    DECLARE @Conexion INT = (SELECT TipoFallaID FROM dbo.TiposFalla WHERE Nombre = N'Conexión defectuosa');

    INSERT INTO dbo.OrdenesServicio (VehiculoID, KilometrajeEntrada, FallaReportada, DiagnosticoTecnico, Estado, FechaEntrada, FechaEntrega)
    VALUES (@Toyota, 30000, N'Temperatura elevada y luces intermitentes.', N'Fuga y terminal floja.', N'Entregado',
        DATEADD(DAY, -30, @Hoy), DATEADD(DAY, -29, @Hoy));
    DECLARE @OrdenToyota INT = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO dbo.OrdenesServicio (VehiculoID, KilometrajeEntrada, FallaReportada, DiagnosticoTecnico, Estado, FechaEntrada, FechaEntrega)
    VALUES (@Nissan, 42500, N'Pérdida de refrigerante.', N'Fuga en manguera.', N'Entregado',
        DATEADD(DAY, -12, @Hoy), DATEADD(DAY, -11, @Hoy));
    DECLARE @OrdenNissan INT = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO dbo.OrdenesServicio (VehiculoID, KilometrajeEntrada, FallaReportada, Estado, FechaEntrada)
    VALUES
        (@Toyota, 39800, N'Revisión preventiva.', N'Recibido', DATEADD(HOUR, 9, @Hoy)),
        (@ToyotaSinHistorial, 24000, N'Ruidos al frenar.', N'En Diagnóstico', DATEADD(HOUR, 10, @Hoy));

    INSERT INTO dbo.OrdenFallas (OrdenID, SistemaID, TipoFallaID, Componente)
    VALUES (@OrdenToyota, @Enfriamiento, @Fuga, N'Manguera del radiador');
    DECLARE @FallaToyota INT = CONVERT(INT, SCOPE_IDENTITY());
    INSERT INTO dbo.OrdenFallas (OrdenID, SistemaID, TipoFallaID, Componente)
    VALUES (@OrdenToyota, @Electrico, @Conexion, N'Terminal de batería');
    DECLARE @FallaTerminal INT = CONVERT(INT, SCOPE_IDENTITY());
    INSERT INTO dbo.OrdenFallas (OrdenID, SistemaID, TipoFallaID, Componente)
    VALUES (@OrdenNissan, @Enfriamiento, @Fuga, N'Manguera del radiador');
    DECLARE @FallaNissan INT = CONVERT(INT, SCOPE_IDENTITY());

    INSERT INTO dbo.OrdenManoObra (OrdenID, OrdenFallaID, Descripcion, Costo) VALUES
        (@OrdenToyota, @FallaToyota, N'Cambiar manguera', 450.00),
        (@OrdenToyota, @FallaTerminal, N'Ajustar terminal', 150.00),
        (@OrdenNissan, @FallaNissan, N'Cambiar manguera', 300.00),
        (@OrdenNissan, NULL, N'Inspección general', 100.00);

    INSERT INTO dbo.OrdenRefacciones (OrdenID, OrdenFallaID, RefaccionID, Cantidad, PrecioUnitario) VALUES
        (@OrdenToyota, @FallaToyota, @Manguera, 1, 350.00),
        (@OrdenToyota, @FallaTerminal, @Terminal, 2, 50.00),
        (@OrdenNissan, @FallaNissan, @Manguera, 1, 350.00);

    INSERT INTO dbo.MantenimientosRealizados (OrdenID, MantenimientoID, FechaServicio, KilometrajeServicio) VALUES
        (@OrdenToyota, @ReglaToyota, DATEADD(DAY, -29, @Hoy), 30000),
        (@OrdenNissan, @ReglaNissan, DATEADD(DAY, -11, @Hoy), 42500);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
