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
    <h2>Catálogo - Unidad V</h2>
    <nav id="uni5_botonera">
        <ul>
            <li><a href="catalogo.php?tipo=id#contenido">Sillón Capri</a></li>
            <li><a href="catalogo.php?tipo=etiqueta#contenido">Mesa Ipanema</a></li>
            <li><a href="catalogo.php?tipo=clase#contenido">Banco Venecia</a></li>
        </ul>
    </nav>
    <?php 
    if (isset($_GET['tipo'])) {
        switch ($_GET['tipo']) {
            case 'id':
                $imagen = 'sillon1.jpg';
                $titulo = 'Producto: Sillón Capri';
                $precio = 'Precio: $345.00';
                $info = 'Características: Concebida para ser utilizada tanto bajo techo como a la intemperie. La madera de origen brasilera está acabada con un recubrimiento de Resina Polisten que la embellece.';
                break;

            case 'etiqueta':
                $imagen = 'ipanema.jpg';
                $titulo = 'Producto: Mesa Ipanema';
                $precio = 'Precio: $500.00';
                $info = 'Características: Se trata de una colección de muebles de madera de eucaliptos, certificada con el sello FSC y concebida para ser utilizada tanto bajo techo como a la intemperie. La madera es de origen brasilera. Las medidas son: 120 cms.';
                break;

            case 'clase':
                $imagen = 'venecia.jpg';
                $titulo = 'Producto: Banco Venecia';
                $precio = 'Precio: $450.00';
                $info = 'Características: Se trata de una colección de muebles de madera de eucaliptos, certificada con el sello FSC (SWCOC-091) y concebida para ser utilizada tanto bajo techado como a la intemperie. La madera es de origen brasilera. Las medidas son: 120 cms.';
                break;

            default:
                $imagen = ' ';
                $titulo = ' ';
                $precio = ' ';
                $info = ' ';
                break;
        }
    ?>  
    <div id="#contUni5">
        <div id="infoCat">
            <p><?php echo $titulo;?><p>
            <p><?php echo $precio;?></p>
            <p><?php echo $info;?></p>
        </div>
        <div id="#imgCat">
            <img src="imagenes/<?php echo $imagen;?>" alt="">
        </div>
    </div>
    <?php } ?>
    </section>

<footer>
<p>Desarrollado por <a href="http://www.elearning-total.com" target="_new">Programador web con PHP y MySQL</a></p></footer>
</section>
</body>
</html>