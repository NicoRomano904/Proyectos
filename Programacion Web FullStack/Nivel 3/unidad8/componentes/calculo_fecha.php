<?php 
$diaEvento = $_POST['dia'];
$mesEvento = $_POST['mes'];
$anioEvento = $_POST['anio'];

$evento = date("Y-m-d", mktime(0, 0, 0, $mesEvento, $diaEvento, $anioEvento));

$fechaHoy = date("Y-m-d");

if(strtotime($evento) < strtotime($fechaHoy)){
    header("Location: ../unidad2.php?pasado");
} else {
    $calculo = strtotime($evento) - strtotime($fechaHoy);
    $dias = intval($calculo / 86400);
    header("Location: ../unidad2.php?dias=".$dias);
}
?>  