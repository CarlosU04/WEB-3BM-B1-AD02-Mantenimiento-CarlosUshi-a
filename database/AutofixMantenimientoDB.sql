-- =====================================================================
-- Script de Base de Datos - AUTOFIX EVOL (AD02 - CRUD de Mantenimientos)
-- Estudiante: Carlos Ushiña
-- Motor: SQL Server / SQL Server Express
-- =====================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'AutofixMantenimientoDB')
BEGIN
    CREATE DATABASE AutofixMantenimientoDB;
END
GO

USE AutofixMantenimientoDB;
GO

-- 1. Tabla Vehiculos
IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Placa NVARCHAR(10) NOT NULL,
        Marca NVARCHAR(100) NOT NULL,
        Modelo NVARCHAR(100) NOT NULL,
        Anio INT NOT NULL,
        Kilometraje INT NOT NULL,
        CONSTRAINT UQ_Vehiculos_Placa UNIQUE (Placa),
        CONSTRAINT CK_Vehiculos_Kilometraje CHECK (Kilometraje >= 0),
        CONSTRAINT CK_Vehiculos_Anio CHECK (Anio >= 1900 AND Anio <= 2100)
    );
END
GO

-- 2. Tabla TiposMantenimiento
IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposMantenimiento (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(250) NULL,
        CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE (Nombre)
    );
END
GO

-- 3. Tabla Mantenimientos
IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Mantenimientos (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        IdVehiculo INT NOT NULL,
        IdTipoMantenimiento INT NOT NULL,
        Fecha DATE NOT NULL,
        Hora TIME NOT NULL,
        Kilometraje INT NOT NULL,
        Estado NVARCHAR(30) NOT NULL CONSTRAINT DF_Mantenimientos_Estado DEFAULT N'Pendiente',
        Observaciones NVARCHAR(500) NULL,
        CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo)
            REFERENCES dbo.Vehiculos(Id) ON DELETE NO ACTION,
        CONSTRAINT FK_Mantenimientos_TiposMantenimiento FOREIGN KEY (IdTipoMantenimiento)
            REFERENCES dbo.TiposMantenimiento(Id) ON DELETE NO ACTION,
        CONSTRAINT CK_Mantenimientos_Kilometraje CHECK (Kilometraje >= 0),
        CONSTRAINT CK_Mantenimientos_Estado CHECK (Estado IN (N'Pendiente', N'En Proceso', N'Completado', N'Cancelado'))
    );
END
GO

-- =====================================================================
-- Datos iniciales (Mínimo 5 vehículos y 5 tipos de mantenimiento)
-- =====================================================================

IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos)
BEGIN
    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
    (N'PBX-1234', N'Chevrolet', N'Sail', 2021, 45000),
    (N'PBA-5678', N'Toyota', N'Corolla', 2022, 32000),
    (N'PCQ-9012', N'Kia', N'Sportage', 2020, 68500),
    (N'PDF-3456', N'Hyundai', N'Tucson', 2023, 18200),
    (N'PGT-7890', N'Nissan', N'Versa', 2019, 84000);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento)
BEGIN
    INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion) VALUES
    (N'Cambio de Aceite y Filtros', N'Reemplazo de aceite sintético/semi-sintético y filtro de aceite y aire.'),
    (N'Alineación y Balanceo', N'Calibración de ángulos de dirección y balanceo de neumáticos.'),
    (N'Revisión de Frenos', N'Inspección y cambio de pastillas, discos y líquido de frenos.'),
    (N'Diagnóstico Computarizado', N'Escaneo electrónico completo de sensores y módulos del motor.'),
    (N'Mantenimiento Preventivo General', N'Revisión multipunto de fluidos, suspensión, batería y luces.');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Mantenimientos)
BEGIN
    INSERT INTO dbo.Mantenimientos (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones) VALUES
    (1, 1, CAST(GETDATE() AS DATE), '09:30:00', 45200, N'Pendiente', N'Cliente solicita aceite 5W-30.'),
    (2, 3, DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), '11:00:00', 32500, N'En Proceso', N'Revisión de pastillas delanteras por ruido al frenar.'),
    (3, 4, DATEADD(DAY, -2, CAST(GETDATE() AS DATE)), '15:00:00', 68500, N'Completado', N'Check engine revisado; sensor O2 limpio.');
END
GO
