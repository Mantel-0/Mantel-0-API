CREATE DATABASE Mantel0;

SELECT name, database_id, create_date 
FROM sys.databases 
WHERE name = 'Mantel0';

USE Mantel0;
CREATE TABLE alergeno(
    Id_Alergeno INT IDENTITY(1, 1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Descripcion VARCHAR(MAX)
);