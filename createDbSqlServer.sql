CREATE DATABASE Mantel0;

SELECT name, database_id, create_date 
FROM sys.databases 
WHERE name = 'Mantel0';

USE Mantel0;

CREATE TABLE Usuario (
    Id_Usuario INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(100) NOT NULL,
    Contrasenia NVARCHAR(20) NOT NULL,
    Telefono NVARCHAR(15) NOT NULL,
    Fecha_Registro DATETIME NOT NULL DEFAULT GETDATE(),
    Nombre_Comercial NVARCHAR(100) NOT NULL,
    CIF NVARCHAR(9) NOT NULL,
    Persona_Contacto NVARCHAR(120) NOT NULL,
    Direccion NVARCHAR(100) NOT NULL,
    Codigo_Postal NVARCHAR(5) NOT NULL,
    Ciudad NVARCHAR(100) NOT NULL,
    Provincia NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(20) NOT NULL

    CONSTRAINT UQ_Usuario_CIF UNIQUE (CIF),
    CONSTRAINT Usuario_Email CHECK (Email LIKE '%_@_%._%')
);

CREATE TABLE Hosteleria (
    Id_Usuario INT,
    Tipo_Establecimiento NVARCHAR(50) NOT NULL,
    Horario_Apertura NVARCHAR(10) NOT NULL,
    Horario_Cierre NVARCHAR(10) NOT NULL,
    Latitud DECIMAL NOT NULL,
    Longitud DECIMAL NOT NULL

    CONSTRAINT PK_Hosteleria PRIMARY KEY (Id_Usuario),
    CONSTRAINT FK_Hosteleria_Usuario FOREIGN KEY (Id_Usuario) REFERENCES Usuario(Id_Usuario) ON DELETE CASCADE
);