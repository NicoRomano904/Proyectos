<?php 
session_start();
$usuario = $_POST['Mail'];
$contraseña = $_POST['Pass'];

if ($usuario == 'cliente@gmail.com' && $contraseña == 'phpintermedio'){
    $_SESSION['acceso'] = $usuario;
    header("Location: ../clientes.php?ok");
} else{
    header("Location: ../clientes.php?error");
}
?>