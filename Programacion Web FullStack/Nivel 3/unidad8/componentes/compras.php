<?php 
include("../recursos.php");

$producto->insertar_productos($_POST['producto'], $_POST['descripcion'], $_POST['precio']);

header("Location: ../unidad7.php?ok");
?>