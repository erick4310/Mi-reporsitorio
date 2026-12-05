USE DB_HYDRA;
GO

-- 1. PROVEEDORES (IDs generados: 1, 2, 3)
INSERT INTO PROVEEDOR (nombre_empresa, contacto, telefono, correo, estatus_proveedor)
VALUES 
    ('Importadora Pacífico S.A. de C.V.', 'Carlos Mendoza', '462-118-4590', 'ventas@impacifico.mx', 'Activo'),
    ('Distribuidora Global León', 'Fernanda Ruiz', '477-302-8812', 'fruiz@globalleon.com', 'Activo'),
    ('Comercializadora Oriental Bajío', 'Kenji Takahashi', '462-624-1904', 'contacto@orientalbajio.mx', 'Inactivo');
GO

-- 2. PRODUCTOS (IDs generados: 1, 2, 3)
INSERT INTO PRODUCTO (nombre_producto, categoria, stock_minimo, precio_costo, descripcion, estatus_producto)
VALUES 
    ('Termo Acero Inoxidable 1L', 'Hogar', 5, 145.50, 'Termo térmico doble pared importado, caja con 12 piezas', 'Activo'),
    ('Audífonos Bluetooth TWS Pro', 'Electrónica', 4, 210.00, 'Audífonos inalámbricos con estuche de carga, caja con 20 piezas', 'Activo'),
    ('Set Herramientas Precisión 32pzs', 'Ferretería', 3, 98.00, 'Estuche magnético para electrónica, caja con 15 piezas', 'Activo');
GO

-- 3. USUARIOS (IDs generados: 1, 2, 3, 4)
-- Contraseñas de prueba en texto plano antes del hash SHA-256:
-- admin_duena   -> Duena2026!
-- bodega_juan   -> Bodega2026!
-- mostrador_ana -> Venta2026!
-- calidad_luis  -> Calidad2026!
INSERT INTO USUARIO (nombre_usuario, contrasena_hash, rol, estatus_usuario)
VALUES 
    ('admin_duena',   CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Duena2026!'), 2),   'Dueña',                   'Activo'),
    ('bodega_juan',   CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Bodega2026!'), 2),  'Bodeguero (Almacenista)', 'Activo'),
    ('mostrador_ana', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Venta2026!'), 2),   'Vendedor',                'Activo'),
    ('calidad_luis',  CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'Calidad2026!'), 2), 'Calidad',                 'Activo');
GO

-- 4. CAJAS EN INVENTARIO FÍSICO
-- Producto 1 tiene exactamente 5 cajas en 'Bodega' (al límite de stock_minimo = 5)
INSERT INTO CAJA (id_caja, id_producto, id_proveedor, cantidad_piezas, ubicacion_pasillo, numero_pedimento, estatus)
VALUES 
    ('HYD-BOX-001', 1, 1, 12, 'Pasillo A - Rack 1', '26-47-3812-0014', 'Bodega'),
    ('HYD-BOX-002', 1, 1, 12, 'Pasillo A - Rack 1', '26-47-3812-0014', 'Bodega'),
    ('HYD-BOX-003', 1, 1, 12, 'Pasillo A - Rack 1', '26-47-3812-0014', 'Bodega'),
    ('HYD-BOX-004', 1, 1, 12, 'Pasillo A - Rack 2', '26-47-3812-0015', 'Bodega'),
    ('HYD-BOX-005', 1, 1, 12, 'Pasillo A - Rack 2', '26-47-3812-0015', 'Bodega'),
    ('HYD-BOX-006', 2, 2, 20, 'Pasillo B - Rack 1', '26-47-3812-0019', 'Bodega'),
    ('HYD-BOX-007', 2, 2, 20, 'Mostrador Principal', '26-47-3812-0019', 'Mostrador'),
    ('HYD-BOX-008', 3, 1, 15, 'Zona Cuarentena',    '26-47-3812-0022', 'Dañado'),
    ('HYD-BOX-009', 3, 1, 15, 'Pasillo C - Rack 3', '26-47-3812-0022', 'Vendido');
GO

-- 5. BITÁCORA DE MOVIMIENTOS (folio_movimiento se autogenera como HYD-000001...)
INSERT INTO MOVIMIENTO (id_caja, id_usuario, tipo_movimiento, observacion)
VALUES 
    ('HYD-BOX-001', 2, 'Entrada', 'Recepción lote inicial importación'),
    ('HYD-BOX-002', 2, 'Entrada', 'Recepción lote inicial importación'),
    ('HYD-BOX-003', 2, 'Entrada', 'Recepción lote inicial importación'),
    ('HYD-BOX-004', 2, 'Entrada', 'Recepción segundo embarque'),
    ('HYD-BOX-005', 2, 'Entrada', 'Recepción segundo embarque'),
    ('HYD-BOX-006', 2, 'Entrada', 'Recepción electrónica'),
    ('HYD-BOX-007', 2, 'Salida',  'Transferencia a piso de venta'),
    ('HYD-BOX-008', 4, 'Merma',   'Bloqueo por daño en traslado'),
    ('HYD-BOX-009', 3, 'Salida',  'Venta de caja cerrada en mostrador');
GO

-- 6. REGISTRO DE MERMA (Vinculado a la caja bloqueada HYD-BOX-008)
INSERT INTO MERMA (id_caja, motivo_defecto, observacion, id_usuario)
VALUES 
    ('HYD-BOX-008', 'Empaque Defectuoso', 'Caja aplastada por humedad en contenedor; 6 estuches rotos.', 4);
GO

-- VERIFICACIÓN RÁPIDA DE DATOS Y FOLIOS GENERADOS
SELECT id_usuario, nombre_usuario, rol, contrasena_hash FROM USUARIO;
SELECT id_movimiento, folio_movimiento, id_caja, tipo_movimiento, fecha_hora FROM MOVIMIENTO;
GO