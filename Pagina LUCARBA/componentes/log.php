<?php 
session_start();

$usuario = $_POST['usuario'];
$contraseña = $_POST['pass'];

if($usuario == 'fredyRomano' && $contraseña == 'nico0406marcos2408'){
    $_SESSION['acceso'] = $usuario;
    header("Location: ../iniciar_sesion.php?ok");
} else {
    header("Location: ../iniciar_sesion.php?error");
}
?>