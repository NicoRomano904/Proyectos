<?php 

//$mail = $_POST['mail'];
//$pass = password_hash($_POST['pass'], PASSWORD_DEFAULT, array('cost'=>4));

include("../recursos.php");

$registro->registrar_usuario($_POST['mail'], password_hash($_POST['pass'], PASSWORD_DEFAULT, array('cost'=>4)));

header("Location: ../unidad8.php?registrado");
?>