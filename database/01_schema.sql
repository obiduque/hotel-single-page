CREATE DATABASE `hotel`;
CREATE TABLE `tb_hotel` (
  `id` int(11) NOT NULL AUTO_INCREMENT PRIMARY KEY,
  `nombre` varchar(150) NOT NULL,
  `ciudad` varchar(100) NOT NULL,
  `pais` varchar(100) NOT NULL,
  `direccion` varchar(255) DEFAULT NULL,
  `telefono` varchar(30) DEFAULT NULL,
  `email` varchar(150) DEFAULT NULL,
  `calificacion` decimal(2,1) NOT NULL CHECK (`calificacion` between 0 and 5),
  `precio_noche` decimal(10,2) DEFAULT NULL,
  `descripcion` text DEFAULT NULL,
  `imagen` text DEFAULT NULL,
  `imagen_tipo` varchar(50) DEFAULT NULL,
  `activo` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` timestamp NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NULL DEFAULT current_timestamp()
);
CREATE INDEX idx_hoteles_nombre       ON hoteles (nombre);
CREATE INDEX idx_hoteles_calificacion ON hoteles (calificacion);

CREATE USER 'techtest'@'localhost' IDENTIFIED BY 'TechTest';
GRANT ALL PRIVILEGES ON hotel.* TO 'techtest'@'localhost';
FLUSH PRIVILEGES;