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
    Rol NVARCHAR(20) NOT NULL,

    CONSTRAINT Usuario_Email CHECK (Email LIKE '%_@_%._%')
);

CREATE TABLE Hosteleria (
    Id_Usuario INT,
    Tipo_Establecimiento NVARCHAR(50) NOT NULL,
    Horario_Apertura NVARCHAR(10) NOT NULL,
    Horario_Cierre NVARCHAR(10) NOT NULL,
    Latitud DECIMAL NOT NULL,
    Longitud DECIMAL NOT NULL,

    CONSTRAINT PK_Hosteleria PRIMARY KEY (Id_Usuario),
    CONSTRAINT FK_Hosteleria_Usuario FOREIGN KEY (Id_Usuario) REFERENCES Usuario(Id_Usuario) ON DELETE CASCADE
);

CREATE TABLE Organizacion (
    Id_Usuario INT,
    Numero_Registro_Asociaciones NVARCHAR(30) NOT NULL,
    Tipo_Entidad NVARCHAR(50) NOT NULL,
    Numero_Beneficiarios INT,

    CONSTRAINT PK_Organizacion PRIMARY KEY (Id_Usuario),
    CONSTRAINT FK_Organizacion_Usuario FOREIGN KEY (Id_Usuario) REFERENCES Usuario(Id_Usuario) ON DELETE CASCADE
);

CREATE TABLE alergeno(
    Id_Alergeno INT IDENTITY(1, 1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(MAX)
);

CREATE TABLE Ingrediente (
    Id_Ingrediente INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(MAX),
    Imagen NVARCHAR(MAX)
);

CREATE TABLE Tener_Alergenos(
    Id_TenerAlimentos INT IDENTITY(1,1) PRIMARY KEY,
    Ingrediente_Id INT NOT NULL,
    Alergeno_Id INT NOT NULL,

    CONSTRAINT FK_TenerAlergenos_Ingrediente
        FOREIGN KEY (Ingrediente_Id) REFERENCES Ingrediente(Id_Ingrediente)
        ON DELETE CASCADE,

    CONSTRAINT FK_TenerAlergenos_Alergeno
        FOREIGN KEY (Alergeno_Id) REFERENCES Alergeno(Id_Alergeno)
        ON DELETE CASCADE
);

CREATE TABLE Plato(
    Id_Plato INT IDENTITY(1, 1) PRIMARY KEY,
    UsuarioHosteleria_Id INT,
    Nombre NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(MAX),
    Imagen NVARCHAR(MAX) NOT NULL,
    Cantidad_Inicial INT NOT NULL,
    Cantidad_Stock INT,
    Fecha_Limite DATE NOT NULL DEFAULT GETDATE(),
    Estado NVARCHAR(30) DEFAULT 'Disponible',

    CONSTRAINT FK_Hosteleria_Plato FOREIGN KEY (UsuarioHosteleria_Id) REFERENCES Hosteleria(Id_Usuario) ON DELETE CASCADE
);

CREATE TABLE Tener_Ingredientes(
    Id_TenerIngredientes INT IDENTITY(1,1) PRIMARY KEY,
    Plato_Id INT NOT NULL,
    Ingrediente_Id INT NOT NULL,

    CONSTRAINT FK_TenerIngredientes_Plato
        FOREIGN KEY (Plato_Id) REFERENCES Plato(Id_Plato)
        ON DELETE CASCADE,

    CONSTRAINT FK_TenerIngredientes_Ingrediente
        FOREIGN KEY (Ingrediente_Id) REFERENCES Ingrediente(Id_Ingrediente)
        ON DELETE CASCADE
);

CREATE TABLE Pedido (
    Id_Pedido INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioOrganizacion_Id INT NOT NULL,
    Fecha_Hora DATETIME NOT NULL DEFAULT GETDATE(),
    Estado NVARCHAR(30) NOT NULL,

    CONSTRAINT FK_Pedido_Organizacion
    FOREIGN KEY (UsuarioOrganizacion_Id)
    REFERENCES Organizacion(Id_Usuario)
);

CREATE TABLE Lote_Despensa(
    Id_LoteDespensa INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioHosteleria_Id INT NOT NULL,
    Ingrediente_Id INT NOT NULL,
    Nombre NVARCHAR(200) NOT NULL,
    Cantidad_Inicial INT NOT NULL,
    Cantidad_Stock INT NOT NULL,
    Fecha_Limite DATE NOT NULL,
    Estado NVARCHAR(50) NOT NULL,

    CONSTRAINT FK_LoteDespensa_UsuarioHosteleria FOREIGN KEY (UsuarioHosteleria_Id) REFERENCES Hosteleria(Id_Usuario) ON DELETE CASCADE,
    CONSTRAINT FK_LoteDespensa_Ingrediente FOREIGN KEY (Ingrediente_Id) REFERENCES Ingrediente(Id_Ingrediente) ON DELETE CASCADE
);

CREATE TABLE Linea_Pedido_Lote(
    Id_PedidoLinea_Lote INT IDENTITY(1,1) PRIMARY KEY,
    Pedido_Id INT NOT NULL,
    LoteDespensa_Id INT NOT NULL,
    Cantidad INT NOT NULL,

    CONSTRAINT FK_Linea_Pedido_Lote_Pedido FOREIGN KEY (Pedido_Id) REFERENCES Pedido(Id_Pedido) ON DELETE CASCADE,
    CONSTRAINT FK_Linea_Pedido_Lote_LoteDespensa FOREIGN KEY (LoteDespensa_Id) REFERENCES Lote_Despensa(Id_LoteDespensa) ON DELETE CASCADE   
CREATE TABLE Linea_Pedido_Plato(
    Id_Linea_Pedido_Plato INT IDENTITY(1,1) PRIMARY KEY,
    Pedido_Id INT NOT NULL,
    Plato_Id INT NOT NULL,
    Cantidad INT NOT NULL,

    CONSTRAINT FK_Linea_Pedido_Plato_Pedido
        FOREIGN KEY (Pedido_Id) REFERENCES Pedido(Id_Pedido)
        ON DELETE CASCADE,

    CONSTRAINT FK_Linea_Pedido_Plato_Plato
        FOREIGN KEY (Plato_Id) REFERENCES Plato(Id_Plato)
        ON DELETE CASCADE
);

--INSERTAR VALORES EN LAS TABLAS

INSERT INTO Usuario (
    Email, Contrasenia, Telefono, Nombre_Comercial, CIF, 
    Persona_Contacto, Direccion, Codigo_Postal, Ciudad, Provincia, Rol
)
VALUES 
(
    'contacto@bancoalimentoszgz.org', 'Banco2026!', '976123456', 
    'Banco de Alimentos de Zaragoza', 'G50123456', 'María López García', 
    'Calle Mercazaragoza, 14', '50014', 'Zaragoza', 'Zaragoza', 'Organizacion'
),
(
    'info@comedorsanantonio.es', 'Comedor#26', '914567890', 
    'Comedor Social San Antonio', 'G28987654', 'Carlos Martínez Ruiz', 
    'Calle de la Solidaridad, 8', '28005', 'Madrid', 'Madrid', 'Organizacion'
),
(
    'hola@tabernaelpilar.es', 'Pilar2026!', '976987654', 
    'Taberna El Pilar', 'B50987654', 'Javier Gómez Sanz', 
    'Calle Alfonso I, 22', '50003', 'Zaragoza', 'Zaragoza', 'Hosteleria'
),
(
    'reservas@bistrosol.es', 'Bistro#26', '915432109', 
    'Bistró del Sol', 'B28123456', 'Laura Fernández Díaz', 
    'Calle Mayor, 45', '28013', 'Madrid', 'Madrid', 'Hosteleria'
);

INSERT INTO Hosteleria (
    Id_Usuario, Tipo_Establecimiento, Horario_Apertura, Horario_Cierre, Latitud, Longitud
)
VALUES 
(3, 'Restaurante', '12:00', '23:30', 41.6561, -0.8773),
(4, 'Restaurante', '13:00', '00:00', 40.4168, -3.7038);

INSERT INTO Organizacion (
    Id_Usuario, Numero_Registro_Asociaciones, Tipo_Entidad, Numero_Beneficiarios
)
VALUES 
(1, 'ASOC-AR-2010-0045', 'Asociacion', 1200),
(2, 'ASOC-MD-2015-0892', 'Fundacion', 350);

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

INSERT INTO Ingrediente (Nombre, Descripcion, Imagen)
VALUES
    ('Pan de hamburguesa brioche', 'Pan tierno de proveedor con sésamo', 'https://ejemplo.com/img/pan-brioche.jpg'),
    ('Queso Cheddar', 'Queso cheddar curado en lonchas', 'https://ejemplo.com/img/cheddar.jpg'),
    ('Salsa Pesto', 'Salsa de albahaca, piñones y queso parmesano', 'https://ejemplo.com/img/pesto.jpg'),
    ('Salsa César', 'Salsa cremosa con anchoas, huevo, queso y mostaza', 'https://ejemplo.com/img/cesar.jpg'),
    ('Salsa de Soja', 'Salsa de soja fermentada tradicional', 'https://ejemplo.com/img/soja.jpg'),
    ('Gambas peladas', 'Gambas congeladas listas para plancha', 'https://ejemplo.com/img/gambas.jpg'),
    ('Tomate natural', 'Tomate de huerta fresco en rodajas', 'https://ejemplo.com/img/tomate.jpg'),
    ('Aceite de oliva virgen extra', 'AOVE primera prensada en frío', 'https://ejemplo.com/img/aove.jpg');

INSERT INTO Tener_Alergenos (Ingrediente_Id, Alergeno_Id)
VALUES
    (1, 1),
    (1, 3),
    (1, 7),
    (1, 11),
    (2, 7),
    (3, 7),
    (3, 8),
    (4, 3),
    (4, 4),
    (4, 7),
    (4, 10),
    (5, 1),
    (5, 6),
    (6, 2),
    (6, 12);

INSERT INTO Plato (
    UsuarioHosteleria_Id, Nombre, Descripcion, Imagen, 
    Cantidad_Inicial, Cantidad_Stock, Fecha_Limite, Estado
)
VALUES 
(
    3, 'Hamburguesa Clásica Cheddar', 
    'Hamburguesa en pan brioche con queso cheddar fundido y tomate natural.', 
    'https://ejemplo.com/img/hamburguesa-cheddar.jpg', 
    10, 6, DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), 'Disponible'
),
(
    3, 'Ensalada César de la Casa', 
    'Ensalada fresca con salsa César tradicional, tomate natural y toque de AOVE.', 
    'https://ejemplo.com/img/ensalada-cesar.jpg', 
    8, 8, DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), 'Disponible'
),
(
    4, 'Gambas Salteadas a la Soja', 
    'Gambas peladas a la plancha salteadas con salsa de soja y aceite de oliva virgen extra.', 
    'https://ejemplo.com/img/gambas-soja.jpg', 
    12, 4, CAST(GETDATE() AS DATE), 'Disponible'
),
(
    4, 'Tosta de Tomate y Pesto', 
    'Base de tomate natural de huerta con salsa pesto casera y un chorrito de AOVE.', 
    'https://ejemplo.com/img/tosta-pesto.jpg', 
    15, 0, CAST(GETDATE() AS DATE), 'Agotado'
),
(
    3, 'Burger Gourmet al Pesto', 
    'Pan brioche con queso cheddar, salsa pesto y rodajas de tomate fresco.', 
    'https://ejemplo.com/img/burger-pesto.jpg', 
    6, 3, DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), 'Disponible'
);

INSERT INTO Tener_Ingredientes (Plato_Id, Ingrediente_Id)
VALUES 
    (1, 1),
    (1, 2),
    (1, 7),
    (2, 4),
    (2, 7),
    (2, 8),
    (3, 6),
    (3, 5),
    (3, 8),
    (4, 3),
    (4, 7),
    (4, 8),
    (5, 1),
    (5, 2),
    (5, 3),
    (5, 7);

INSERT INTO Pedido (
    UsuarioOrganizacion_Id, Fecha_Hora, Estado
)
VALUES
(1, '2026-12-01 10:30:00', 'Recibido'),
(2, '2026-12-01 12:15:00', 'EnCurso'),
(1, '2026-12-02 09:00:00', 'EnCurso'),
(2, '2026-12-02 11:45:00', 'Preparado'),
(1, '2026-12-02 16:20:00', 'Enviado');

INSERT INTO Lote_Despensa (
    UsuarioHosteleria_Id, Ingrediente_Id, Nombre, Cantidad_Inicial, Cantidad_Stock, Fecha_Limite, Estado
)
VALUES
(3, 1, 'Tomates maduros (Caja 10kg)', 20, 10, '2026-12-08', 'Disponible'),
(3, 2, 'Pan del día (Barras)', 30, 0, '2026-12-04', 'Agotado'),
(4, 3, 'Leche entera (Briks 1L)', 40, 20, '2026-12-15', 'Disponible'),
(4, 4, 'Patatas de guarnición (Sacos 5kg)', 15, 5, '2026-12-20', 'Disponible'),
(3, 5, 'Yogures naturales (Packs x4)', 25, 0, '2026-12-10', 'Agotado'),
(4, 6, 'Manzanas Golden (Cajas 8kg)', 12, 8, '2026-12-18', 'Disponible');

INSERT INTO Linea_Pedido_Lote (
    Pedido_Id, LoteDespensa_Id, Cantidad
)
VALUES
(1, 1, 5),
(1, 2, 30),
(2, 3, 12),
(2, 4, 5),
(3, 1, 5),
(3, 5, 10),
(4, 3, 8),
(4, 5, 15),
(5, 4, 5),
(5, 6, 4);
(2, '2026-12-02 09:00:00', 'EnCurso'),
(1, '2026-12-02 11:45:00', 'Preparado'),
(1, '2026-12-02 16:20:00', 'Enviado');

INSERT INTO Linea_Pedido_Plato(Pedido_Id, Plato_Id, Cantidad)
VALUES
    (1, 1, 2),
    (1, 2, 1),
    (2, 3, 3),
    (2, 4, 2),
    (3, 5, 1),
    (4, 1, 2),
    (4, 3, 1),
    (5, 2, 3),
    (5, 5, 2);
