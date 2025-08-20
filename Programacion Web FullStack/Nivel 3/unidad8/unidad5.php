<?php session_start();?>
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
		<h2>Consultas</h2>
	</section>
	<aside>
	<form action="componentes/cargar.php" method="POST" enctype="multipart/form-data">
		<input type="text" name="nombre" placeholder="Nombre" required>
		<input type="text" name="apellido" placeholder="Apellido" required>
		<input type="email" name="email" placeholder="Correo Electronico" required>
		<textarea name="consulta" placeholder="Consulta" cols="21" rows="5" required></textarea>
		<img src="componentes/imagen_captcha.php" alt="">
		<input type="text" name="captcha" placeholder="Captcha" required>
		<input type="submit" name="envio">
	</form>
	<?php 
		function contenido_captcha(){
			$array = "1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
			$clave = '';
			for ($i=0; $i < 8; $i++) { 
				$clave .= $array[rand(0, 61)];
			}
			return $clave;
		}
		$_SESSION['captcha'] = contenido_captcha();
	?>
  </aside>
  <section>
		<?php 
		if(isset($_GET['ok'])){
			echo "<p>Enviado correctamente.</p>";
		} 
		else if(isset($_GET['error'])){
			echo "<p>Captcha incorrecto.</p>";
		}
		// include("componentes/cargar.php") 
		?>
  </section>
	<footer>
		<a href="https://site.elearning-total.com/courses/?com=lb">Programación en PHP y MySQL - Nivel Avanzado</a>
	</footer>
 
</div>
</body>
</html>