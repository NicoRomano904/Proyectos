<?php
$nombreConsulta = $_POST['nombre'];
$apellidoConsulta = $_POST['apellido'];
$correoConsulta = $_POST['correo'];
$Consulta = $_POST['consulta'];

include("conexion.php");

//En caso de repetirse algun usuario
/*$consultaMail = mysqli_query($conexion, "SELECT correo FROM consultas WHERE correo='$correoConsulta'");

if(mysqli_num_rows($consultaMail)==1)
{
    header("Location: ../contacto.php?existe");
} 
else 
{
*/

//Envio de datos
mysqli_query($conexion, "INSERT INTO consultas VALUES(DEFAULT, '$nombreConsulta', '$apellidoConsulta', '$correoConsulta', '$Consulta')");

header("Location: ../contacto.php?ok_registro");

//}
?>