<?php
session_start();
include("conexion.php");

$nombre = $_POST['nombre'];
$apellido = $_POST['apellido'];
$email = $_POST['email'];
$consulta = $_POST['consulta'];
$captcha = $_POST['captcha'];

if ($captcha == $_SESSION['captcha']) {
    //echo "Captcha correcto.";
    mysqli_query($conexion, "INSERT INTO consultas VALUES(DEFAULT, '$nombre', '$apellido', '$email', '$consulta')");
    header("Location: ../unidad5.php?ok");
} else {
    //echo "Captcha incorrecto.";
    header("Location: ../unidad5.php?error");
}

?>