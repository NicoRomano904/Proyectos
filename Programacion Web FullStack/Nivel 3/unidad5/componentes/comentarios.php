<?php
date_default_timezone_set('America/Argentina/Tucuman');
$fechaT = date("F j, Y, g:i a");

if(isset($_POST['envio'])){
    $contenido = "<p>Nombre y Apellido:".$_POST['nombre']."</p><p>Mail:".$_POST['email']."</p><p>Comentario:".$_POST['comentario']."</p><p>Fecha y hora enviada:".$fechaT."</p><hr/>";
    $file1 = fopen("comentarios.txt", "a+");
    fputs($file1, $contenido);
    fpassthru($file1);
    //fwrite($file1);
    fclose($file1);
    header("Location: ../unidad3.php");
}
?>