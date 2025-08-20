<?php 
include("../recursos.php");

$carrito->introducir_compra($_GET['cod']);
header("Location: ../unidad7.php");
?>