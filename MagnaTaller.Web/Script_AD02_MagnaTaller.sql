CREATE DATABASE DosMagnaTallerDb;
GO

USE DosMagnaTallerDb;
GO

-- 1. TABLA VEHICULOS (PLACA ÚNICA)
CREATE TABLE Vehiculos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(15) NOT NULL UNIQUE,
    Marca VARCHAR(50) NOT NULL,
    Modelo VARCHAR(50) NOT NULL,
    Anio INT NOT NULL,
    Kilometraje INT NOT NULL CHECK (Kilometraje >= 0)
);
GO

-- 2. TABLA TIPOS DE MANTENIMIENTO
CREATE TABLE TiposMantenimiento (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(250) NULL
);
GO

-- 3. TABLA MANTENIMIENTOS (RELACIÓN 1:N)
CREATE TABLE Mantenimientos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdVehiculo INT NOT NULL,
    IdTipoMantenimiento INT NOT NULL,
    Fecha DATE NOT NULL,
    Hora TIME NOT NULL,
    Kilometraje INT NOT NULL CHECK (Kilometraje >= 0),
    Estado VARCHAR(30) NOT NULL DEFAULT 'Pendiente',
    Observaciones VARCHAR(500) NULL,
    CONSTRAINT FK_Mantenimientos_Vehiculos FOREIGN KEY (IdVehiculo) REFERENCES Vehiculos(Id),
    CONSTRAINT FK_Mantenimientos_Tipos FOREIGN KEY (IdTipoMantenimiento) REFERENCES TiposMantenimiento(Id)
);
GO

-- DATOS INICIALES (MÍNIMO 5 VEHÍCULOS Y 5 TIPOS DE MANTENIMIENTO)
INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
('PBA-1024', 'Toyota', 'Hilux', 2021, 45000),
('PCQ-3891', 'Chevrolet', 'Sail', 2020, 62000),
('GTR-5510', 'Kia', 'Sportage', 2022, 28500),
('PDD-7420', 'Hyundai', 'Tucson', 2019, 81000),
('ABX-9012', 'Mazda', 'CX-5', 2023, 15200);

INSERT INTO TiposMantenimiento (Nombre, Descripcion) VALUES
('Mantenimiento Preventivo', 'Cambio de aceite, filtros y revisión de niveles generales.'),
('Sistema de Frenos', 'Cambio de pastillas, rectificación de discos y purga hidráulica.'),
('Diagnóstico Electrónico', 'Escaneo computarizado OBD-II y lectura de sensores.'),
('Alineación y Balanceo', 'Calibración de dirección y balanceo de neumáticos.'),
('Sincronización de Motor', 'Limpieza de inyectores, cambio de bujías y filtro de aire.');
GO
