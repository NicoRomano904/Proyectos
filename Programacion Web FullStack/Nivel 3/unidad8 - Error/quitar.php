<?php 
include("recursos.php");
$carrito->eliminar_compra($_GET['prod'], $_GET['prec']);
header("Location: unidad7.php");
?>