CREATE DATABASE Tienda

USE Tienda

CREATE TABLE Categoria(
IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(50) NOT NULL
)

CREATE TABLE SubCategoria(
IdSubCategoria INT IDENTITY PRIMARY KEY,
Nombre VARCHAR(100) NOT NULL,
IdCategoria INT FOREIGN KEY REFERENCES Categoria(IdCategoria)
)

CREATE TABLE Producto(
IdProducto INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(100) NOT NULL,
Descripcion VARCHAR(500) NULL,
Precio DECIMAL NOT NULL,
Imagen VARBINARY(MAX) NULL,
IdSubCategoria INT FOREIGN KEY REFERENCES SubCategoria(IdSubCategoria)
)

CREATE TABLE Rol(
IdRol INT IDENTITY(1,1) PRIMARY KEY,
Rol VARCHAR(20) NOT NULL
)

CREATE TABLE Auth(
IdAuth INT IDENTITY(1,1) PRIMARY KEY,
Correo VARCHAR(50) NOT NULL,
Contraseña VARCHAR(10) NOT NULL,
IdRol INT FOREIGN KEY REFERENCES Rol(IdRol)
)

CREATE TABLE Usuario(
IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
UserName VARCHAR(50),
Nombre VARCHAR(20) NOT NULL,
ApellidoPaterno VARCHAR (20) NOT NULL,
ApellidoMaterno VARCHAR(20) NULL,
Telefono VARCHAR(20) NOT NULL,
Sexo CHAR(2) NOT NULL,
FechaDeNacimiento DATE NOT NULL,
Imagen VARBINARY(MAX) NULL,
IdAuth INT FOREIGN KEY REFERENCES Auth(IdAuth)
)

CREATE TABLE Estado(
IdEstado INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(50)
)

CREATE TABLE Municipio(
IdMunicipio INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(50),
IdEstado INT FOREIGN KEY REFERENCES Estado(IdEstado)
)

CREATE TABLE Colonia(
IdColonia INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(50) NOT NULL,
CodigoPostal VARCHAR(10) NOT NULL,
IdMunicipio INT FOREIGN KEY REFERENCES Municipio(IdMunicipio)
)

CREATE TABLE Direccion(
IdDireccion INT IDENTITY(1,1) PRIMARY KEY,
Calle VARCHAR(50) NOT NULL,
NumeroInterior VARCHAR(20) NULL,
NumeroExterior VARCHAR(20) NOT NULL,
IdColonia INT FOREIGN KEY REFERENCES Colonia(IdColonia)
)

CREATE TABLE Tienda(
IdTienda INT IDENTITY(1,1) PRIMARY KEY,
Nombre VARCHAR(100) NOT NULL,
IdUsuario INT FOREIGN KEY REFERENCES Usuario(IdUsuario)
)

CREATE TABLE TiendaUsuario (
IdTiendaUsuario INT IDENTITY(1,1) PRIMARY KEY,
IdTienda INT FOREIGN KEY REFERENCES Tienda(IdTienda) NOT NULL,
IdUsuario INT FOREIGN KEY REFERENCES Usuario(IdUsuario) NOT NULL,
);

CREATE TABLE ProductoTienda(
IdProductoSucursal INT IDENTITY PRIMARY KEY,
IdProducto INT FOREIGN KEY REFERENCES Producto(IdProducto),
IdTienda INT FOREIGN KEY REFERENCES Tienda(IdTienda),
Stock INT
)


INSERT INTO Rol(Rol) VALUES
('Administrador'),
('Usuario')

INSERT INTO Auth(Correo, Contraseña, IdRol) VALUES
('angel12345@gmail.com', 'angel007#', 1),
('miguel12345@gmail.com', 'miguel008#', 2)

SELECT * FROM Auth

INSERT INTO Usuario(UserName,Nombre, ApellidoPaterno, ApellidoMaterno, Telefono, Sexo, FechaDeNacimiento, Imagen, IdAuth) VALUES
('angel127','Angel', 'Aparicio', 'Nava', '7443183358', 'H', '2001-11-01', null,1),
('miguel240','Miguel', 'Aparicio', 'Nava', '7443183340', 'H', '2005-01-21', null, 2)



INSERT INTO Categoria (Nombre)
VALUES
    ('Semillas'),
    ('Frutos Secos'),
    ('Granos'),
    ('Legumbres'),
    ('Especias y Hierbas'),
    ('Botanas Saludables'),
    ('Chips y Galletas');

-- Semillas
INSERT INTO SubCategoria (Nombre, IdCategoria) VALUES
('Semillas de Cereales', 1),
('Semillas de Hortalizas', 1);

-- Frutos Secos
INSERT INTO SubCategoria (Nombre, IdCategoria) VALUES
('Frutos de Cáscara', 2),
('Frutos Deshidratados', 2);

-- Granos
INSERT INTO SubCategoria (Nombre, IdCategoria) VALUES
('Cereales', 3),
('Pseudocereales', 3);

-- Legumbres
INSERT INTO SubCategoria (Nombre, IdCategoria) VALUES
('Legumbres Secas', 4),
('Legumbres Frescas', 4);

-- Especias y Hierbas
INSERT INTO SubCategoria (Nombre, IdCategoria) VALUES
('Especias', 5),
('Hierbas', 5);

-- Botanas Saludables
INSERT INTO SubCategoria (Nombre, IdCategoria) VALUES
('Frutas Deshidratadas', 6),
('Vegetales Deshidratados', 6);

-- Chips y Galletas
INSERT INTO SubCategoria (Nombre, IdCategoria) VALUES
('Chips', 7),
('Galletas', 7);

-- Productos de Semillas de Cereales
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Quinoa', 'Semilla rica en proteínas y aminoácidos esenciales', 12.99, 1),
('Amaranto', 'Pseudocereal con alto contenido de proteínas y minerales', 10.50, 1),
('Trigo Sarraceno', 'Semilla sin gluten con alto valor nutricional', 8.75, 1),
('Mijo', 'Cereal altamente nutritivo y de fácil digestión', 7.25, 1),
('Espelta', 'Variedad antigua de trigo con alto contenido en fibra', 9.99, 1);

-- Productos de Semillas de Hortalizas
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Albahaca', 'Semillas de albahaca para cultivo o consumo', 5.50, 2),
('Cilantro', 'Semillas de cilantro para cocina o siembra', 4.75, 2),
('Perejil', 'Semillas de perejil fresco para huerto', 4.25, 2),
('Hinojo', 'Semillas aromáticas con propiedades digestivas', 6.20, 2),
('Apio', 'Semillas de apio para cultivo orgánico', 5.75, 2);

-- Productos de Frutos de Cáscara
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Almendras', 'Almendras naturales crudas sin sal', 15.99, 3),
('Nueces', 'Nueces peladas mitades y cuartos', 14.50, 3),
('Avellanas', 'Avellanas tostadas sin piel', 16.25, 3),
('Pistachos', 'Pistachos tostados con sal marina', 18.75, 3),
('Anacardos', 'Anacardos crudos sin tostar', 13.99, 3);

-- Productos de Frutos Deshidratados
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Arándanos Secos', 'Arándanos rojos deshidratados sin azúcar añadido', 9.99, 4),
('Pasas', 'Pasas sultanas sin semillas', 6.50, 4),
('Higos Secos', 'Higos deshidratados naturales', 8.25, 4),
('Dátiles', 'Dátiles medjool premium', 12.75, 4),
('Ciruelas Pasas', 'Ciruelas deshidratadas sin conservantes', 7.99, 4);

-- Productos de Cereales
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Arroz Integral', 'Arroz integral de grano largo', 4.99, 5),
('Avena', 'Copos de avena integral 100% natural', 3.75, 5),
('Cebada', 'Cebada perlada para guisos y sopas', 4.25, 5),
('Maíz', 'Maíz seco para pozole o molienda', 5.50, 5),
('Trigo', 'Trigo burgol para ensaladas y cocina', 4.99, 5);

-- Productos de Pseudocereales
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Amaranto', 'Semillas de amaranto para cocinar', 7.50, 6),
('Quinoa Roja', 'Quinoa roja orgánica de alta calidad', 10.99, 6),
('Quinoa Negra', 'Quinoa negra con alto contenido en proteínas', 11.50, 6),
('Trigo Sarraceno', 'Trigo sarraceno descascarillado', 8.75, 6),
('Chía', 'Semillas de chía ricas en omega-3', 9.25, 6);

-- Productos de Legumbres Secas
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Lentejas', 'Lentejas pardinas de cultivo ecológico', 3.99, 7),
('Garbanzos', 'Garbanzos secos tamaño extra', 4.25, 7),
('Frijoles Negros', 'Frijoles negros para frijoles charros', 5.50, 7),
('Frijoles Rojos', 'Frijoles rojos para sopas y guisos', 5.25, 7),
('Alubias', 'Alubias blancas de cocción rápida', 4.75, 7);

-- Productos de Legumbres Frescas
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Guisantes Frescos', 'Guisantes frescos en vaina', 6.99, 8),
('Habas Frescas', 'Habas frescas de temporada', 7.50, 8),
('Judías Verdes Frescas', 'Judías verdes planas para cocinar', 5.75, 8),
('Edamame', 'Vainas de soja frescas', 8.25, 8),
('Habichuelas', 'Habichuelas tiernas para ensaladas', 6.50, 8);

-- Productos de Especias
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Curry', 'Mezcla de especias curry medio picante', 4.99, 9),
('Pimentón', 'Pimentón dulce de La Vera', 5.50, 9),
('Pimienta Negra', 'Pimienta negra en grano molida al momento', 6.25, 9),
('Comino', 'Comino molido para adobar carnes', 4.75, 9),
('Nuez Moscada', 'Nuez moscada entera para rallar', 7.99, 9);

-- Productos de Hierbas
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Albahaca', 'Albahaca fresca en maceta', 3.50, 10),
('Orégano', 'Orégano seco mediterráneo', 4.25, 10),
('Romero', 'Romero fresco en rama', 3.99, 10),
('Tomillo', 'Tomillo limonero para cocinar', 4.50, 10),
('Salvia', 'Salvia fresca para infusiones', 5.25, 10);

-- Productos de Frutas Deshidratadas
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Manzana Deshidratada', 'Rodajas de manzana deshidratada sin azúcar', 8.99, 11),
('Plátano Deshidratado', 'Chips de plátano natural', 7.50, 11),
('Mango Deshidratado', 'Tiras de mango deshidratado', 9.75, 11),
('Piña Deshidratada', 'Piña deshidratada en trozos', 8.25, 11),
('Coco Deshidratado', 'Virutas de coco deshidratado', 6.99, 11);

-- Productos de Vegetales Deshidratados
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Chips de Kale', 'Hojas de kale deshidratadas con sal marina', 5.99, 12),
('Chips de Zanahoria', 'Rodajas de zanahoria deshidratada', 6.50, 12),
('Chips de Remolacha', 'Chips de remolacha natural', 7.25, 12),
('Chips de Calabacín', 'Rodajas finas de calabacín deshidratado', 6.75, 12),
('Chips de Espinaca', 'Hojas de espinaca crujientes', 5.99, 12);

-- Productos de Chips
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Papas Fritas Clásicas', 'Chips de patata clásicas con sal', 2.99, 13),
('Papas Fritas con Sal de Mar', 'Chips con sal marina natural', 3.25, 13),
('Papas Fritas Barbacoa', 'Sabor barbacoa ahumado', 3.50, 13),
('Papas Fritas con Queso', 'Chips con sabor a queso cheddar', 3.75, 13),
('Papas Fritas Chile Limón', 'Sabor picante con toque cítrico', 3.50, 13);

-- Productos de Galletas
INSERT INTO Producto (Nombre, Descripcion, Precio, IdSubCategoria) VALUES
('Galletas de Avena', 'Galletas integrales con copos de avena', 4.50, 14),
('Galletas de Chocolate', 'Galletas con chips de chocolate negro', 5.25, 14),
('Galletas de Jengibre', 'Galletas especiadas con jengibre', 4.99, 14),
('Galletas de Mantequilla', 'Galletas tipo shortbread', 5.50, 14),
('Galletas de Limón', 'Galletas con aroma a limón', 4.75, 14);

--Sucursal
INSERT INTO Tienda (Nombre) VALUES
('Sucursal Centro'),
('Sucursal Norte'),
('Sucursal Sur'),
('Sucursal Este'),
('Sucursal Oeste');

-- Sucursal 1 (Productos 1-14)
INSERT INTO ProductoTienda (IdProducto, IdTienda, Stock) VALUES
(1, 1, 10), 
(2, 1, 15), 
(3, 1, 8), 
(4, 1, 12), 
(5, 1, 20),
(6, 1, 5), 
(7, 1, 18), 
(8, 1, 10), 
(9, 1, 7), 
(10, 1, 14),
(11, 1, 9), 
(12, 1, 11), 
(13, 1, 16), 
(14, 1, 13);

-- Sucursal 2 (Productos 15-28)
INSERT INTO ProductoSucursal (IdProducto, IdSucursal, Stock) VALUES
(15, 2, 12), 
(16, 2, 6), 
(17, 2, 19), 
(18, 2, 8), 
(19, 2, 14),
(20, 2, 7), 
(21, 2, 22), 
(22, 2, 9), 
(23, 2, 11), 
(24, 2, 15),
(25, 2, 10), 
(26, 2, 13), 
(27, 2, 17), 
(28, 2, 5);

-- Sucursal 3 (Productos 29-42)
INSERT INTO ProductoSucursal (IdProducto, IdSucursal, Stock) VALUES
(29, 3, 18), 
(30, 3, 7), 
(31, 3, 12), 
(32, 3, 9), 
(33, 3, 15),
(34, 3, 6), 
(35, 3, 20), 
(36, 3, 11), 
(37, 3, 8), 
(38, 3, 14),
(39, 3, 10), 
(40, 3, 16), 
(41, 3, 13), 
(42, 3, 7);

-- Sucursal 4 (Productos 43-56)
INSERT INTO ProductoSucursal (IdProducto, IdSucursal, Stock) VALUES
(43, 4, 9), 
(44, 4, 14), 
(45, 4, 6), 
(46, 4, 18), 
(47, 4, 11),
(48, 4, 8), 
(49, 4, 15), 
(50, 4, 12), 
(51, 4, 7), 
(52, 4, 20),
(53, 4, 10), 
(54, 4, 13), 
(55, 4, 16), 
(56, 4, 9);

-- Sucursal 5 (Productos 57-70)
INSERT INTO ProductoSucursal (IdProducto, IdSucursal, Stock) VALUES
(57, 5, 15), 
(58, 5, 8), 
(59, 5, 12), 
(60, 5, 19),
(61, 5, 7),
(62, 5, 14), 
(63, 5, 10), 
(64, 5, 16), 
(65, 5, 9), 
(66, 5, 13),
(67, 5, 11), 
(68, 5, 18), 
(69, 5, 6), 
(70, 5, 20);

DELETE FROM Producto
DBCC CHECKIDENT ('AAparicioProgramacionNCapas.dbo.Producto', RESEED, 0)

DELETE FROM SubCategoria
DBCC CHECKIDENT ('AAparicioProgramacionNCapas.dbo.SubCategoria', RESEED, 0)

DELETE FROM Categoria
DBCC CHECKIDENT ('AAparicioProgramacionNCapas.dbo.Categoria', RESEED, 0)

