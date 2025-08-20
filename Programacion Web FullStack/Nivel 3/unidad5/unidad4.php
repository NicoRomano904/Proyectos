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
		<h2>Imágenes con PHP</h2>
	</section>
	<aside>
    <?php 
		if(imagetypes() & IMG_GIF){
			echo "<p>El formato GIF es valido </p>";
		} else {
			echo "<p>el formato GIF NO es valido </p>";
		}
		if(imagetypes() & IMG_PNG){
			echo "<p>El formato PNG es valido </p>";
		} else {
			echo "<p>el formato PNG NO es valido </p>";
		}
		if(imagetypes() & IMG_JPEG){
			echo "<p>El formato JPEG es valido </p>";
		} else {
			echo "<p>el formato JPEG NO es valido </p>";	
		}
	?>
  </aside>
<section>
<h2>Marca de Agua</h2>
<img src="./componentes/marca_de_agua.php" alt="">
<h2>Thumnails</h2>
<?php include("./componentes/thumnails.php"); ?>
<img src="./imagenes/thumb.jpg" alt="">
<p>Imagen Original: </p>
<img src="./imagenes/unidad4.jpg" alt="">
</section>
	<footer>
		<a href="https://site.elearning-total.com/courses/?com=lb">Programación en PHP y MySQL - Nivel Avanzado</a>
	</footer>

</div>
</body>
</html>