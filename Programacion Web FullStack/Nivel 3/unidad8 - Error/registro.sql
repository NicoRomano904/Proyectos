-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 17-05-2024 a las 01:18:48
-- Versión del servidor: 10.4.32-MariaDB
-- Versión de PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `phpavanzado`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `registro`
--

CREATE TABLE `registro` (
  `mail` varchar(120) NOT NULL,
  `pass` varchar(60) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `registro`
--

INSERT INTO `registro` (`mail`, `pass`) VALUES
('asdas@asd', '$2y$04$D8dMVBrUUO1PoASa3BQi2.vPm3jpjuWylu9UZKuiMy.KIP4fRiPVO'),
('asdsa@asda', '$2y$04$Z4/b9l/VzV1axeRHa8xt2.rO5zQ0.JjugBCnP3LU.VxB.A0JREwW6'),
('nico@a', '$2y$04$7N/h1NhIhLKugoCa6q7DPuBwr1VgOkfKy/rEKSNALFOGdLAVssPjW'),
('nico@gmail', '$2y$04$liHwq5WwYtj4EHTwKckFQ.6hF/cYExivKCfOEBIAofiJDnb6GrveO'),
('nicokp9@gmail.com', '$2y$04$dE5Pl6MwMeyfJcUc1QUN7eY2bmV1Wkrl4waNqQxn4xjyeYeAEcfKm'),
('nicoromano904@gmail.com', '$2y$04$OYGb1.w.e9GvRpiZG8jSi.uCZQ8hcYxtbauzC8tbq.Y79gR7tV9JW'),
('us@123', '$2y$04$82EQDV9nOMjgrNE4PIJDXeK7viTR7ndtCfqyjYkKUVYEAkLrotFyS'),
('usuario@123', '$2y$04$iV0Mh.iDdkPS0zaAzN9dFeyLFxy3K/355AKV0ER3RUpCUxISvBQBi');

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `registro`
--
ALTER TABLE `registro`
  ADD PRIMARY KEY (`mail`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
