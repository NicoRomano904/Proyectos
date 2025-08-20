<?php 
include("recursos.php");

$carrito->introducir_compra($_GET['cod'], $_GET['prod'], $_GET['des'], $_GET['prec']);
header("Location: unidad7.php");

?>