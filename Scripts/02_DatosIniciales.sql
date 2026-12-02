-- Scripts/02_DatosIniciales.sql
-- Carga los tipos de movimiento y tres clientes antes de ejecutar el batch.
USE MovimientosDb;
GO

INSERT INTO TiposMovimiento (Codigo, Descripcion) VALUES
    ('INGRESO', N'Ingreso de dinero'),
    ('EGRESO',  N'Egreso de dinero');

INSERT INTO Clientes (Dni, Nombre) VALUES
    ('30111222', N'Ana Gomez'),
    ('33444555', N'Bruno Perez'),
    ('36777888', N'Carla Diaz');   -- sin movimientos en el CSV: no debe aparecer en el resumen
GO

-- Opcional, para volver a probar desde cero (borra solo los movimientos):
-- DELETE FROM Movimientos;
