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
    <h2>Contáctenos - Unidad VIII</h2>
    
    <form action="componentes/enviar_consulta.php" method="POST">
        <input type="text" placeholder="Nombre" required name="nombre" maxlength="30">
        <input type="text" placeholder="Apellido" required name="apellido" maxlength="50">
        <input type="email" placeholder="Correo Electronico" required name="correo" maxlength="100">
        <textarea rows="10" placeholder="Consulta" required name="consulta" maxlength="500"></textarea>
        <input type="submit" value= "Enviar">
    </form>
    <?php 
        if(isset($_GET['ok_registro'])){
            echo "<p>Consulta enviada.</p>";
        }
    ?>
    </section>

    
<footer>
Desarrollado por <a href="http://www.elerning-total.com" target="_new">Programador web con PHP y MySQL</a></footer>
</section>
</body>
</html>