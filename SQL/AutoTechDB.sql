
CREATE DATABASE AutoTechDB;
GO

USE AutoTechDB;
GO


---tabla de vehiculos
CREATE TABLE Vehiculos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL UNIQUE,
    Marca VARCHAR(50) NOT NULL,
    Modelo VARCHAR(50) NOT NULL,
    Anio INT NOT NULL,
    Kilometraje INT NOT NULL CHECK (Kilometraje >= 0)
);


---tabla de tipo de manteminientos 
CREATE TABLE TiposMantenimiento (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(80) NOT NULL,
    Descripcion VARCHAR(200)
);


----tabla de mantenimientos 

CREATE TABLE Mantenimientos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdVehiculo INT NOT NULL,
    IdTipoMantenimiento INT NOT NULL,
    Fecha DATE NOT NULL,
    Hora TIME(0) NOT NULL,
    Kilometraje INT NOT NULL CHECK (Kilometraje >= 0),
    Estado VARCHAR(20) NOT NULL DEFAULT 'Pendiente',
    Observaciones VARCHAR(250),

    FOREIGN KEY (IdVehiculo)
        REFERENCES Vehiculos(Id),

    FOREIGN KEY (IdTipoMantenimiento)
        REFERENCES TiposMantenimiento(Id),

    CHECK (Estado IN ('Pendiente', 'En proceso', 'Finalizado', 'Cancelado'))
);


---vehiculos

INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
VALUES
('PBA-1234', 'Chevrolet', 'Aveo', 2018, 85000),
('PBC-5678', 'Toyota', 'Corolla', 2022, 32000),
('PDE-2345', 'Kia', 'Sportage', 2020, 56000),
('PFE-6789', 'Hyundai', 'Tucson', 2021, 45000),
('PGA-3456', 'Nissan', 'Sentra', 2019, 72000);


---tipo de mantenimientos
INSERT INTO TiposMantenimiento (Nombre, Descripcion)
VALUES
('Cambio de aceite', 'Cambio de aceite y filtro'),
('Revision de frenos', 'Revision de pastillas y discos'),
('Alineacion y balanceo', 'Ajuste y balanceo de ruedas'),
('Mantenimiento general', 'Revision general del vehiculo'),
('Cambio de bateria', 'Revision y reemplazo de bateria');



SELECT * FROM Vehiculos;

SELECT * FROM TiposMantenimiento;

SELECT * FROM Mantenimientos;