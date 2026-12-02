-- Scripts/01_CrearTablas.sql
-- Crea la base y las tablas del TP "Importacion de movimientos y resumen por cliente".

IF DB_ID('MovimientosDb') IS NULL
    CREATE DATABASE MovimientosDb;
GO

USE MovimientosDb;
GO

CREATE TABLE Clientes (
    Id      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY,
    Dni     VARCHAR(20)       NOT NULL,
    Nombre  NVARCHAR(100)     NOT NULL,
    CONSTRAINT UQ_Clientes_Dni UNIQUE (Dni)
);
GO

CREATE TABLE TiposMovimiento (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TiposMovimiento PRIMARY KEY,
    Codigo      VARCHAR(10)       NOT NULL,
    Descripcion NVARCHAR(100)     NOT NULL,
    CONSTRAINT UQ_TiposMovimiento_Codigo UNIQUE (Codigo),
    CONSTRAINT CK_TiposMovimiento_Codigo CHECK (Codigo IN ('INGRESO', 'EGRESO'))
);
GO

CREATE TABLE Movimientos (
    Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Movimientos PRIMARY KEY,
    ClienteId        INT               NOT NULL,
    TipoMovimientoId INT               NOT NULL,
    Fecha            DATE              NOT NULL,
    Importe          DECIMAL(18,2)     NOT NULL,
    CONSTRAINT FK_Movimientos_Clientes        FOREIGN KEY (ClienteId)        REFERENCES Clientes(Id),
    CONSTRAINT FK_Movimientos_TiposMovimiento FOREIGN KEY (TipoMovimientoId) REFERENCES TiposMovimiento(Id),
    CONSTRAINT CK_Movimientos_Importe CHECK (Importe > 0)
);
GO

CREATE INDEX IX_Movimientos_ClienteId ON Movimientos(ClienteId);
CREATE INDEX IX_Movimientos_TipoMovimientoId ON Movimientos(TipoMovimientoId);
GO
