<?php 
$unidadSQL = $_POST['unidad'];
$fechaSQL = $_POST['fecha'];

include("conexion.php");

mysqli_query($conexion, "INSERT INTO clases VALUES(DEFAULT, '$unidadSQL', '$fechaSQL')");

header("Location: ../unidad1.php?ok");
?>