<?php 
include("conexion.php");

$datos = mysqli_query($conexion, "SELECT * FROM clases");

while($listado = mysqli_fetch_array($datos)) 
{

?>
<p>Unidad: <?php echo $listado['unidad']; ?> | Fecha: <?php echo $listado['fecha']; ?></p>

<?php } ?>