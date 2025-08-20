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
    <h2>Noticias - Unidad VI</h2>
    <section id="Vector">
        <?php
        $vector = array(
        array('titulo'=>'Curso de programacion Fullstack','info'=>'Conviértete en uno de los Programadores Certificados más buscados en la industria del Software a Nivel Global.
        Esta Diplomatura fue especialmente diseñado por expertos Universitarios, para capacitarte en el desarrollo de Sistemas Web Dinámicos iniciando con HTML5, CSS3, Javascript y Bootstrap.', 'imagen'=>'Banner.jpg'), 
        array('titulo'=>'Sillon Capri','info'=>'Concebida para ser utilizada tanto bajo techo como a la intemperie. La madera de origen brasilera está acabada con un recubrimiento de Resina Polisten que la embellece.', 'imagen'=>'sillon1.jpg'), 
        array('titulo'=>'Mesa Ipanema','info'=>'Se trata de una colección de muebles de madera de eucaliptos, certificada con el sello FSC y concebida para ser utilizada tanto bajo techo como a la intemperie. La madera es de origen brasilera. Las medidas son: 120 cms.', 'imagen'=>'ipanema.jpg'),
        array('titulo'=>'Banco Venecia','info'=>'Se trata de una colección de muebles de madera de eucaliptos, certificada con el sello FSC (SWCOC-091) y concebida para ser utilizada tanto bajo techado como a la intemperie. La madera es de origen brasilera. Las medidas son: 120 cms.', 'imagen'=>'venecia.jpg')
        );
        
        for ($i=0; $i<4; $i++){
        ?>

        <div class="caja">
            <div class="imgCaja">
                <img src="imagenes/<?php echo $vector[$i]['imagen'];?>" alt="">
            </div>
            <div class="infocaja">
                <h3><?php echo $vector[$i]['titulo'];?></h3>
                <p><?php echo $vector[$i]['info'];?></p>
            </div>
        </div>
        
        <?php } ?>

    </section>
    
    </section>

<footer>
<p>Desarrollado por <a href="http://www.elerning-total.com" target="_new">Programador web con PHP y MySQL</a></p></footer>
</section>
</body>
</html>