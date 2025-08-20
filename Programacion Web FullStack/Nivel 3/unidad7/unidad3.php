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
		<h2>Comentarios</h2>
	</section>
	<aside>
    <form action="componentes/comentarios.php" method="POST" enctype="multipart/form-data">
		<input type="text" name="nombre" placeholder="Nombre y Apellido" required>
		<input type="email" name="email" placeholder="Correo Electronico" required>
		<textarea name="comentario" placeholder="Comentario" cols="21" rows="5" required></textarea>
		<input type="submit" name="envio">
	</form>
  </aside>
  <div id="comentarios">
	<section>
		
		<?php
			include('componentes/comentarios.php');
			$file1 = fopen('componentes/comentarios.txt', 'r');
			//fputs($file1, $contenido);
			fpassthru($file1);
			//fwrite($file1);
			fclose($file1);
		?>

	</section>
  </div>
	<footer>
		<a href="https://site.elearning-total.com/courses/?com=lb">Programación en PHP y MySQL - Nivel Avanzado</a>
	</footer>
 
</div>
</body>
</html>