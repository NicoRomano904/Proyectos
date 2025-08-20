<?php session_start();?>
<!DOCTYPE html>
<html lang="ES">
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
		<h2>Registro</h2>
	</section>
	<aside>
    <?php if (isset($_SESSION['admin'])) {?>

	<?php } else {?>
		<h3>Registro de usuario</h3>
		<form action="componentes/cargarusuario.php" method="POST">
			<input type="email" name="mail" placeholder="Email" required>
			<input type="password" name="pass" placeholder="Contraseña" maxlength="10" required>
			<input type="submit" value="Registrar">
		</form>
		<?php 
			if(isset($_GET['registrado'])){
				echo "<p>Usuario registrado correctamente.</p>";
			}
		?>
		<h3>Ingreso de usuario</h3>
		<form action="componentes/verificarusuario.php" method="POST">
			<input type="email" name="mail" maxlength="120" placeholder="Email" required>
			<input type="password" name="pass" placeholder="Contraseña" maxlength="10" required>
			<input type="submit" value="Ingresar">
		</form>
	<?php 
		if(isset($_GET['usuarioExiste'])){
			echo "<p>Se inició sesión correctamente</p>";
		}
		
		if(isset($_GET['usuarioNoExiste'])){
			echo "<p>Usuario no existe.</p>";
		}
	} 
	?>
  </aside>
	<footer>
		<a href="https://site.elearning-total.com/courses/?com=lb">Programación en PHP y MySQL - Nivel Avanzado</a>
	</footer>
 
</div>
</body>
</html>