-- ============================================================================
-- PROYECTO: Sistema de Control y Gestión de Inventarios HYDRA
-- MÓDULO: Base de Datos Relacional SQL Server (T-SQL para SSMS)
-- ============================================================================

CREATE DATABASE DB_HYDRA;
GO

USE DB_HYDRA;
GO

-- 1. TABLA: PROVEEDOR
CREATE TABLE PROVEEDOR (
    id_proveedor INT IDENTITY(1,1) NOT NULL,
    nombre_empresa VARCHAR(100) NOT NULL,
    contacto VARCHAR(100) NOT NULL,
    telefono VARCHAR(20) NULL,
    correo VARCHAR(100) NULL,
    estatus_proveedor VARCHAR(10) DEFAULT 'Activo' NOT NULL,
    CONSTRAINT PK_PROVEEDOR PRIMARY KEY CLUSTERED (id_proveedor),
    CONSTRAINT CK_PROVEEDOR_Estatus CHECK (estatus_proveedor IN ('Activo', 'Inactivo'))
);
GO

-- 2. TABLA: PRODUCTO [Catálogo Maestro]
CREATE TABLE PRODUCTO (
    id_producto INT IDENTITY(1,1) NOT NULL,
    nombre_producto VARCHAR(100) NOT NULL,
    categoria VARCHAR(50) NOT NULL,
    stock_minimo INT DEFAULT 5 NOT NULL,
    precio_costo DECIMAL(10,2) NOT NULL,
    descripcion VARCHAR(250) NULL,
    estatus_producto VARCHAR(10) DEFAULT 'Activo' NOT NULL,
    CONSTRAINT PK_PRODUCTO PRIMARY KEY CLUSTERED (id_producto),
    CONSTRAINT CK_PRODUCTO_StockMinimo CHECK (stock_minimo >= 0),
    CONSTRAINT CK_PRODUCTO_PrecioCosto CHECK (precio_costo >= 0.00),
    CONSTRAINT CK_PRODUCTO_Estatus CHECK (estatus_producto IN ('Activo', 'Inactivo'))
);
GO

-- 3. TABLA: USUARIO [Seguridad y Control de Acceso]
CREATE TABLE USUARIO (
    id_usuario INT IDENTITY(1,1) NOT NULL,
    nombre_usuario VARCHAR(50) NOT NULL,
    contrasena_hash VARCHAR(256) NOT NULL,
    rol VARCHAR(50) NOT NULL,
    estatus_usuario VARCHAR(10) DEFAULT 'Activo' NOT NULL,
    fecha_creacion DATETIME DEFAULT GETDATE() NOT NULL,
    CONSTRAINT PK_USUARIO PRIMARY KEY CLUSTERED (id_usuario),
    CONSTRAINT UQ_USUARIO_Nombre UNIQUE (nombre_usuario),
    CONSTRAINT CK_USUARIO_Rol CHECK (rol IN ('Dueña', 'Bodeguero (Almacenista)', 'Vendedor', 'Calidad'))
);
GO

-- 4. TABLA: CAJA [Inventario Físico]
CREATE TABLE CAJA (
    id_caja VARCHAR(50) NOT NULL,
    id_producto INT NOT NULL,
    id_proveedor INT NOT NULL,
    cantidad_piezas INT NOT NULL,
    ubicacion_pasillo VARCHAR(50) NOT NULL,
    numero_pedimento VARCHAR(15) NULL, -- CA-08.1: Trazabilidad por caja/embarque
    estatus VARCHAR(20) DEFAULT 'Bodega' NOT NULL,
    CONSTRAINT PK_CAJA PRIMARY KEY CLUSTERED (id_caja),
    CONSTRAINT FK_CAJA_PRODUCTO FOREIGN KEY (id_producto) REFERENCES PRODUCTO(id_producto),
    CONSTRAINT FK_CAJA_PROVEEDOR FOREIGN KEY (id_proveedor) REFERENCES PROVEEDOR(id_proveedor),
    CONSTRAINT CK_CAJA_Cantidad CHECK (cantidad_piezas > 0),
    CONSTRAINT CK_CAJA_Estatus CHECK (estatus IN ('Bodega', 'Mostrador', 'Dañado', 'Vendido'))
);
GO

-- 5. TABLA: MOVIMIENTO [Bitácora Histórica de Entradas/Salidas]
CREATE TABLE MOVIMIENTO (
    id_movimiento INT IDENTITY(1,1) NOT NULL,
    folio_movimiento AS ('HYD-' + RIGHT('000000' + CAST(id_movimiento AS VARCHAR(10)), 6)) PERSISTED,
    id_caja VARCHAR(50) NOT NULL,
    id_usuario INT NOT NULL,
    tipo_movimiento VARCHAR(20) NOT NULL,
    fecha_hora DATETIME DEFAULT GETDATE() NOT NULL,
    observacion VARCHAR(250) NULL,
    CONSTRAINT PK_MOVIMIENTO PRIMARY KEY CLUSTERED (id_movimiento),
    CONSTRAINT FK_MOVIMIENTO_CAJA FOREIGN KEY (id_caja) REFERENCES CAJA(id_caja) ON UPDATE CASCADE,
    CONSTRAINT FK_MOVIMIENTO_USUARIO FOREIGN KEY (id_usuario) REFERENCES USUARIO(id_usuario),
    CONSTRAINT CK_MOVIMIENTO_Tipo CHECK (tipo_movimiento IN ('Entrada', 'Salida', 'Ajuste', 'Merma'))
);
GO

-- 6. TABLA: MERMA [Registro de Calidad y Bloqueos]
CREATE TABLE MERMA (
    id_merma INT IDENTITY(1,1) NOT NULL,
    id_caja VARCHAR(50) NOT NULL,
    motivo_defecto VARCHAR(50) NOT NULL,
    observacion VARCHAR(500) NOT NULL,
    fecha_registro DATETIME DEFAULT GETDATE() NOT NULL,
    id_usuario INT NULL,
    CONSTRAINT PK_MERMA PRIMARY KEY CLUSTERED (id_merma),
    CONSTRAINT UQ_MERMA_Caja UNIQUE (id_caja), -- Evita duplicar merma sobre la misma caja
    CONSTRAINT FK_MERMA_CAJA FOREIGN KEY (id_caja) REFERENCES CAJA(id_caja) ON UPDATE CASCADE,
    CONSTRAINT FK_MERMA_USUARIO FOREIGN KEY (id_usuario) REFERENCES USUARIO(id_usuario)
);
GO

-- ÍNDICES NO AGRUPADOS (RF-03: Consultas rápidas en menos de 2 segundos)
CREATE NONCLUSTERED INDEX IX_PRODUCTO_BusquedaMostrador
ON PRODUCTO (nombre_producto, categoria)
INCLUDE (precio_costo, stock_minimo, estatus_producto);
GO

CREATE NONCLUSTERED INDEX IX_CAJA_UbicacionPasillo
ON CAJA (ubicacion_pasillo)
INCLUDE (id_producto, estatus, cantidad_piezas);
GO

CREATE NONCLUSTERED INDEX IX_CAJA_Estatus_Producto
ON CAJA (estatus, id_producto)
INCLUDE (ubicacion_pasillo, cantidad_piezas);
GO