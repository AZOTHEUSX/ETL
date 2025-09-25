CREATE DATABASE AnalisisVentas;
GO
USE AnalisisVentas;
GO
CREATE TABLE Fuentes (
    fuente_id INT PRIMARY KEY,
    nombre_fuente NVARCHAR(100) NOT NULL,
    tipo_fuente NVARCHAR(50) NOT NULL
);
CREATE TABLE Productos (
    producto_id INT PRIMARY KEY,
    nombre NVARCHAR(100) NOT NULL,
    categoria NVARCHAR(50),
    precio_unitario DECIMAL(10,2) NOT NULL,
    fuente_id INT NOT NULL,
    FOREIGN KEY (fuente_id) REFERENCES Fuentes(fuente_id)
);
CREATE TABLE Clientes (
    cliente_id INT PRIMARY KEY,
    nombre NVARCHAR(100) NOT NULL,
    email NVARCHAR(100),
    telefono NVARCHAR(20),
    ciudad NVARCHAR(50)
);
CREATE TABLE Ventas (
    venta_id INT PRIMARY KEY,
    producto_id INT NOT NULL,
    cliente_id INT NOT NULL,
    fecha_venta DATE NOT NULL,
    cantidad INT NOT NULL,
    precio_unitario DECIMAL(10,2) NOT NULL,
    total DECIMAL(12,2) NOT NULL,
    FOREIGN KEY (producto_id) REFERENCES Productos(producto_id),
    FOREIGN KEY (cliente_id) REFERENCES Clientes(cliente_id)
);
CREATE TABLE Facturas (
    factura_id INT PRIMARY KEY,
    venta_id INT NOT NULL UNIQUE,
    fecha_emision DATE NOT NULL,
    metodo_pago NVARCHAR(50),
    FOREIGN KEY (venta_id) REFERENCES Ventas(venta_id)
);