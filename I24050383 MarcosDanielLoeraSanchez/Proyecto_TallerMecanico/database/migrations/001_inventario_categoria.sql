-- Ejecutar sobre la base de taller existente. Conserva las categorías y existencias actuales.
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.Inventario', N'U') IS NULL
    THROW 51001, N'Selecciona la base de TallerMecanicoApp antes de actualizar Inventario.', 1;

BEGIN TRANSACTION;

IF COL_LENGTH(N'dbo.Inventario', N'Categoria') IS NULL
BEGIN
    ALTER TABLE dbo.Inventario ADD Categoria NVARCHAR(80) NOT NULL
        CONSTRAINT DF_Inventario_Categoria DEFAULT (N'Motor y Afinación');
END
ELSE
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.Inventario')
          AND name = N'Categoria' AND system_type_id = TYPE_ID(N'nvarchar')
          AND max_length = 160 AND is_nullable = 0
    )
        THROW 51002, N'La columna Categoria existente debe ser NVARCHAR(80) NOT NULL.', 1;

    IF EXISTS (
        SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.Inventario') AND name = N'Categoria' AND default_object_id = 0
    )
        ALTER TABLE dbo.Inventario ADD CONSTRAINT DF_Inventario_Categoria
            DEFAULT (N'Motor y Afinación') FOR Categoria;
END;

COMMIT TRANSACTION;
