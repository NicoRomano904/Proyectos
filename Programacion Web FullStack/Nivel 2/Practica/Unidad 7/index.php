<!DOCTYPE html >
<html>
<head>
<meta charset="utf-8" />
<title>Programador web con PHP y MySQL</title>
<link href="estilos.css" rel="stylesheet"/>
</head>

<body>
<?php 
    $nombre = 'Alfredo Nicolás Romano';
    $edad = 20;
    $cursado = 2;
    $cursoFinalizado = 1;
    $total = 3 ;

    $linea1 = 'EVALUACIÓN';
    $linea2 = 'INTEGRADORA';    
    $linea3 = 'PHP y MySQL';

    $horasCursado = 90.5;
    $horasRegistradas = 40;
    $horasText1 = 'Horas registradas: ';
    $horasText2 = 'Horas totales: ';


    $finalizador = false;
?>
<section id="contenedor">
	<header>
    	<nav id="botonera_principal">
        	<ul>
            	<li><a href="index.php">Home</a></li><li><a href="catalogo.php">Catálogo</a></li><li><a href="noticias.php">Noticias</a></li><li><a href="clientes.php">Clientes</a></li><li><a href="contacto.php">Contáctenos</a></li>
            </ul>
        </nav>
        <div id="marca">
        	<h1>Programador Web con PHP y MySQL<br/>Nivel Intermedio</h1>
        </div>
    </header>
    <section id="contenido">
    <h2>Unidad IV - Introducción a PHP</h2>
    <div id="uni4_1">
        <h2> Datos del estudiante </h2>
        <ul>
            <li>Nombre: <?php echo $nombre; ?> </li>
            <li>Edad: <?php echo $edad; ?></li>
            <li>Año de cursado: <?php echo $cursado; ?></li>
        </ul>
    </div>
    <div id="uni4_2">
            <?php echo $linea1."<br/>";
            echo $linea2."<br/>";
            echo $linea3; ?>
    </div>
    <div id="uni4_3"></div>
    
        <?php echo $horasText1; 
        echo $horasRegistradas."<br/>"; 
        echo $horasText2; 
        echo $horasCursado?>

    <div id="uni4_4">
        <li>Años para finalizar: <?php echo $total-$cursado*$cursoFinalizado."<br/>"; ?></li>
        <li>Variables: </li>
        <ul><?php echo $total."<br/>";  echo $cursado."<br/>"; echo $cursoFinalizado."<br/>";?> </ul>
        <li>Operación realizada: <?php echo $total; ?> - <?php echo $cursado; ?> * <?php echo$cursoFinalizado;?> </li>
    </div>
    </section>

<footer>
<p>Desarrollado por <a href="http://www.elearning-total.com" target="_new">Programador web con PHP y MySQL</a></p></footer>
</section>
</body>
</html>