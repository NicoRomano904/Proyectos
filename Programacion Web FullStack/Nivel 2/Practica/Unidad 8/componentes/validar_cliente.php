<?php 
session_start();
$usuario = $_POST['Mail'];
$contraseña = $_POST['Pass'];

/*
include("conexion.php");

$consultarDatos = mysqli_query($conexion, "SELECT usuario, categoria FROM consultas WHERE Mail='$usuario' AND Pass ='$constraseña'")
*/

if ($usuario == 'cliente@gmail.com' && $contraseña == 'phpintermedio'){
    $_SESSION['acceso'] = $usuario;
    header("Location: ../clientes.php?ok");
} else{
    header("Location: ../clientes.php?error");
}
?>