<!DOCTYPE html>
<h<tml lang="ES">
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
		<h2>Usuarios</h2>
	</section>
	<aside>
   		<!--<form action="componentes/caract_usuarios.php" method="POST" enctype="multipart/form-data">
		<input type="text" name="nombre" placeholder="Nombre" required>
		<input type="text" name="apellido" placeholder="Apellido" required>
		<input type="date" name="fecha_nacimiento" placeholder="dd-mm-yyyy" value="" required>
		<input type="submit" name="enviar" placeholder="Enviar"> 
	</form> -->
		
  </aside>
  <section>
	<?php 
		include ("componentes/caract_usuarios.php");
		
	?>
  </section>
	<footer>
		<a href="https://site.elearning-total.com/courses/?com=lb">Programación en PHP y MySQL - Nivel Avanzado</a>
	</footer>
 
</div>
</body>
</html>