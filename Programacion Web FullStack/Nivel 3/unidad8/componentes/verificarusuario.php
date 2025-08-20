<?php 
require_once("../recursos.php");

// Verificar si se han enviado datos del formulario
if(isset($_POST['mail']) && isset($_POST['pass'])) {
    // Capturar los datos del formulario
    $mail = $_POST['mail'];
    $pass = $_POST['pass'];

    // Inicializar el objeto registro
    $registro = new log($basedatos);

    // Llamar al método para ingresar usuario
    $registro->ingresar_usuario($mail, $pass);
} else {
    // Redireccionar si no se enviaron datos del formulario
    header("Location: ../unidad8.php");
    exit();
}
?>
