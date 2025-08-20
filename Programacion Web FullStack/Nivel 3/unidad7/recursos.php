<?php
require_once("clases/carga.php");
require_once("clases/basedatos.php");
//require_once("clases/carrito.php");

$basedatos = new BaseDatos('localhost', 'root', '', 'phpavanzado');
$producto = new producto($basedatos);
$carrito = new carrito($basedatos);
?>
