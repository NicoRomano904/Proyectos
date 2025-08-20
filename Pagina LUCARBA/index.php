<?php session_start(); ?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="stylesheet" href="estilos.css">

    <!--CSS Bootstrap-->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous">

    <script src='https://kit.fontawesome.com/a076d05399.js' crossorigin='anonymous'></script>

    <title>LUCARBA</title>
</head>
<body>
    <div>
        <header id="container">
            <div><h1 id="titulo"><a href="index.php">LUCARBA</a></h1></div>
            <?php if (isset($_SESSION['acceso'])) {?>
                <p id="IR"><a href="iniciar_sesion.php">Usuario</a></p><?php } else {?>
                <p id="IR"><a href="iniciar_sesion.php">Iniciar Sesion | Registrarse</a></p>
                <?php }?>
            <nav>
                <?php include("botonera.php");?>
            </nav>
        </header>
        <section id="ofertas">
            <h2>¡Ultimas novedades!</h2>
            <?php include("Ofertas.php");?>
        </section>
        <section>
            
        </section>

        <footer class="footer">
            <div class="footer__addr">
                <h1 class="footer__logo">Informacion de contacto</h1>
            <address>
                <p>Mariano Moreno 1781</p>
            <a class="footer__btn" href="mailto:example@gmail.com">Contactanos</a>
            </address>
        </div>
  
        <ul class="footer__nav">
            <li class="nav__item">
                <h2 class="nav__title">Redes Sociales</h2>
                <ul class="nav__ul">
                <li><a href="#">Facebook</a></li>
                <li><a href="#">Instagram</a></li>    
            </ul>
            </li>
    
        <!--<li class="nav__item nav__item--extra">
            <h2 class="nav__title">Informacion Legal</h2>
            <ul class="nav__ul nav__ul--extra">
                <li><a href="#">Hardware Design</a></li>
                <li><a href="#">Software Design</a></li>
                <li><a href="#">Digital Signage</a></li>
                <li><a href="#">ㅤ</a></li>
                <li><a href="#">ㅤ</a></li>
                <li><a href="#">ㅤ</a></li>
            </ul>
        </li>-->
    
    <li class="nav__item">
      <h2 class="nav__title">Informacion Legal</h2>
      <ul class="nav__ul">
        <li><a href="#">Politica de privacidad</a></li>
        <li><a href="#">Terminos de uso</a></li>
      </ul>
    </li>
  </ul>
  
  <div class="legal">
    <p>&copy; Todos los derechos reservados 2024.</p>
  </div>
</footer>

    </div>
</body>
</html>