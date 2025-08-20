<?php session_start(); ?>
<!DOCTYPE html >
<html>
<head>
<meta charset="utf-8" />
<title>Programador web con PHP y MySQL</title>
<link href="estilos.css" rel="stylesheet"/>
</head>

<body>
<section id="contenedor">
	<header>
    	<nav id="botonera_principal">
        	<ul>
            	<li><a href="index.php">Home</a></li><li><a href="catalogo.php">Catálogo</a></li><li><a href="noticias.php">Noticias</a></li><li><a href="clientes.php">Clientes</a></li><li><a href="contacto.php">Contáctenos</a></li>
            </ul>
        </nav>
        <div id="marca">
        	<h1>Programador web con PHP y MySQL</h1>
    </div>
    </header>
        <section id="contenido">
        <h2>Clientes - Unidad VII</h2>

            <?php 
            if (isset($_SESSION['acceso'])) {
            ?>

                <div id="uni7">
                    <h3>¡Contenido exclusivo para clientes!</h3>
                    <img src="imagenes/Banner.jpg" class="ajustar">
                </div>
                <p><a href="componentes/salir.php">Cerrar Sesion</a></p>

            <?php 
            } else {
            ?>
            
    <div id="cuenta">
        <form action="componentes/validar_cliente.php" method="POST">
            <input type="email" placeholder="Correo Electronico" name="Mail" require>
            <input type="password" placeholder="Contraseña" name="Pass" require>
            <input type="submit" value= "Ingresar">
        </form>
    <?php 
        if(isset($_GET['error'])){
            echo "<p>Los datos ingresados son incorrectos.</p>";
        
        }
    
    ?>
    </div>
    <?php 
        } 
        ?>
    </section>

<footer>
Desarrollado por <a href="http://www.elerning-total.com" target="_new">Programador web con PHP y MySQL</a></footer>
</section>
</body>
</html>