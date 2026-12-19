-- Esquema de base de datos para Punto de Venta.
-- Compatible con MySQL 8.0+ y MariaDB 10.5+.
--
-- Los datos incluidos al final son de demostración (ficticios).
-- La contraseña del usuario admin es "admin123"; cámbiala antes de usar el sistema en producción.

CREATE DATABASE IF NOT EXISTS `bdpymes`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `bdpymes`;

CREATE TABLE IF NOT EXISTS `usuarios` (
  `usuario` VARCHAR(20) NOT NULL,
  `clave` VARCHAR(255) NOT NULL,
  `rol` VARCHAR(20) NOT NULL,
  PRIMARY KEY (`usuario`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `clientes` (
  `codigo` INT NOT NULL,
  `rfc` VARCHAR(15) NOT NULL,
  `nombre` VARCHAR(60) NOT NULL,
  `direccion` VARCHAR(60) NOT NULL,
  `telefono` VARCHAR(10) NOT NULL,
  `email` VARCHAR(60) NOT NULL,
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `proveedores` (
  `codigo` INT NOT NULL,
  `rfc` VARCHAR(15) NOT NULL,
  `nombre` VARCHAR(60) NOT NULL,
  `direccion` VARCHAR(60) NOT NULL,
  `telefono` VARCHAR(10) NOT NULL,
  `email` VARCHAR(60) NOT NULL,
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `articulos` (
  `codigo` VARCHAR(20) NOT NULL,
  `descripcion` VARCHAR(80) NOT NULL,
  `pcompra` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `pventa` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `existencia` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `stockmin` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `stockmax` DECIMAL(12,2) NOT NULL DEFAULT 0,
  `codproveedor` INT NOT NULL DEFAULT 0,
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `deudores` (
  `codcliente` INT NOT NULL,
  `deuda` DECIMAL(12,2) NOT NULL DEFAULT 0,
  PRIMARY KEY (`codcliente`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Datos de demostración (ficticios).
INSERT IGNORE INTO `usuarios` (`usuario`, `clave`, `rol`) VALUES
  ('admin', 'PBKDF2-SHA256$600000$jzwqcbbZTgWhx/II1OazmQ==$VFPKZOUaRUmiuZ+XY+64kfdEo7bJzE6MemD+DceifZM=', 'ADMINISTRADOR');

INSERT IGNORE INTO `clientes` (`codigo`, `rfc`, `nombre`, `direccion`, `telefono`, `email`) VALUES
  (1, 'LOPM900101AB1', 'María López Mendoza', 'Av. Reforma 120, Col. Centro', '5550101', 'maria.lopez@example.com'),
  (2, 'CRSH850614XY2', 'Carlos Ramírez Soto', 'Calle Pino 45, Col. Jardines', '5550102', 'carlos.ramirez@example.com');

INSERT IGNORE INTO `proveedores` (`codigo`, `rfc`, `nombre`, `direccion`, `telefono`, `email`) VALUES
  (1, 'DIE920315JK4', 'Distribuidora Ejemplo, S.A. de C.V.', 'Blvd. Industrial 300', '5550201', 'ventas@ejemplo-distribuidora.test'),
  (2, 'ALML780922MN8', 'Alimentos La Merced', 'Mercado Central Local 12', '5550202', 'pedidos@lamenteced.test');

INSERT IGNORE INTO `articulos` (`codigo`, `descripcion`, `pcompra`, `pventa`, `existencia`, `stockmin`, `stockmax`, `codproveedor`) VALUES
  ('1', 'Azúcar estándar 1 kg', 27.00, 33.00, 40.00, 10.00, 60.00, 1),
  ('2', 'Refresco de cola 600 ml', 15.50, 20.00, 60.00, 12.00, 80.00, 1),
  ('3', 'Café molido 250 g', 42.00, 55.00, 25.00, 6.00, 40.00, 2),
  ('4', 'Galletas de avena 200 g', 12.00, 18.00, 30.00, 8.00, 50.00, 2),
  ('5', 'Agua natural 1 L', 8.00, 12.50, 80.00, 20.00, 100.00, 1);

INSERT IGNORE INTO `deudores` (`codcliente`, `deuda`) VALUES
  (2, 150.00);
