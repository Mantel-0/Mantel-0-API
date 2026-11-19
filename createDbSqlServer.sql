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