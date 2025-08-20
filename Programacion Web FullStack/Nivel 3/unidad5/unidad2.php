<!DOCTYPE html>
<html lang="es">
<head>
	<meta charset="utf-8">
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <link rel="stylesheet" href="estilos.css">
</head>
 
<body>
 
<div class="container">
	<header>
		<h1>Programación en PHP y MySQL - Nivel Avanzado</h1>
	

	<nav>
		<?php include("botonera.php"); ?>
	</nav>
	</header>
	<section>
		<h2>Eventos</h2>
	</section>
	<aside>
		<?php
			$fecha = getdate(time());
		?>
		<p>Hoy es: <?php echo $fecha['mday']."/".$fecha['mon']."/".$fecha['year']?>
  </aside>
  <section id="unidad2">
	<p>Ingrese fecha del evento: </p>

	<form action="componentes/calculo_fecha.php" method="POST">
		<input type="number" name="dia" min="1" max="31" placeholder="Dia" required>
		<!--<select name="mes" placeholder="Mes" required>
			<option value="1">1 - Enero</option>
			<option value="2">2- Febrero</option>
			<option value="3">3 - Marzo</option>
			<option value="4">4 - Abril</option>
			<option value="5">5 - Mayo</option>
			<option value="6">6 - Junio</option>
			<option value="7">7 - Julio</option>
			<option value="8">8 - Agosto</option>
			<option value="9">9 - Septiembre</option>
			<option value="10">10 - Octubre</option>
			<option value="11">11 - Noviembre</option>
			<option value="12">12 - Diciembre</option>-->
		<input type="number" name="mes" min="1" max="12" required placeholder="Mes">
		</select>
		<input type="number" name="anio" min="1" placeholder="Año" required>
		<input type="submit" value= "Ingresar">
	</form>
		<?php 
			if(isset($_GET['pasado'])){
				echo "<p>La fecha que ingresó ya pasó. Ingrese nueva fecha.</p>";
			}
	
			if(isset($_GET['dias'])){
				echo "<p>La fecha del evento se registró para el dia: ".$_GET['dias']."</p>";
			}
			
		?>
	</section>
	<footer>
		<a href="https://site.elearning-total.com/courses/?com=lb">Programación en PHP y MySQL - Nivel Avanzado</a>
	</footer>
 
</div>
</body>
</html>