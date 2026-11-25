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

CREATE TABLE alergeno(
    Id_Alergeno INT IDENTITY(1, 1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(MAX)
);

INSERT INTO alergeno (Nombre, Descripcion)
VALUES
    ('Gluten', 'Cereales que contengan gluten (trigo, centeno, cebada, avena, espelta, kamut o sus variedades híbridas) y productos derivados.'),
    ('Crustáceos', 'Crustáceos y productos a base de crustáceos como gambas, langostinos, cangrejos, bogavantes o cigalas.'),
    ('Huevos', 'Huevos y productos a base de huevo, presentes en salsas, bollería, pastas y rebozados.'),
    ('Pescado', 'Pescado y productos a base de pescado, incluyendo caldos, gelatinas y salsas derivadas.'),
    ('Cacahuetes', 'Cacahuetes y productos a base de cacahuetes, como aceites, mantequillas o harinas.'),
    ('Soja', 'Soja y productos a base de soja, como tofu, salsa de soja, lecitina de soja o bebidas vegetales.'),
    ('Lácteos', 'Leche y sus derivados (incluida la lactosa), como queso, mantequilla, nata o yogur.'),
    ('Frutos de cáscara', 'Almendras, avellanas, nueces, anacardos, pacanas, nueces de Brasil, pistachos, nueces de macadamia y derivados.'),
    ('Apio', 'Apio y productos derivados, habitual en caldos, sopas, ensaladas y mezclas de especias.'),
    ('Mostaza', 'Mostaza y productos derivados, presente en semillas, polvo, salsas y aderezos.'),
    ('Granos de sésamo', 'Granos de sésamo y productos a base de granos de sésamo, como aceite de sésamo, tahini o panes.'),
    ('Dióxido de azufre y sulfitos', 'Sulfitos en concentraciones superiores a 10 mg/kg o 10 mg/litro, comunes en vinos, frutos secos y conservas.'),
    ('Altramuces', 'Altramuces y productos a base de altramuces, utilizados en harinas, panes y productos horneados.'),
    ('Moluscos', 'Moluscos y productos a base de moluscos como mejillones, almejas, calamares, pulpo, ostras o caracoles.');

CREATE TABLE Plato(
    Id_Plato INT IDENTITY(1, 1) PRIMARY KEY,
    UsuarioHosteleria_Id INT,
    Nombre NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(MAX),
    Imagen NVARCHAR(MAX) NOT NULL,
    Cantidad_Inicial INT NOT NULL,
    Cantidad_Stock INT,
    Fecha_Limite DATETIME NOT NULL DEFAULT GETDATE(),
    Estado NVARCHAR(30) DEFAULT 'Disponible'

    CONSTRAINT FK_Hosteleria_Plato FOREIGN KEY (UsuarioHosteleria_Id) REFERENCES Usuario(Id_Usuario) ON DELETE CASCADE
);