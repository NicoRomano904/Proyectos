<?php session_start(); ?>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="stylesheet" href="estilos.css">

    <!--CSS Bootstrap-->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-QWTKZyjpPEjISv5WaRU9OFeRpok6YctnYmDr5pNlyT2bRjXh0JMhjY6hW+ALEwIH" crossorigin="anonymous">

    <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.12.1/css/all.css" crossorigin="anonymous">


    <title>LUCARBA</title>
</head>
<body class="bg">
    <div>
        <header id="container">
            <div><h1 id="titulo"><a href="index.php">LUCARBA</a></h1></div>
            <nav>
            </nav>
        </header>

        <?php 
        if (isset($_SESSION['acceso'])) {
        ?>

        <div id="cont">
            <h3>¡Bienvenido de vuelta!</h3>
            <img src="imagenes/Banner.jpg" class="ajustar">
        </div>
            <h3><a href="index.php">Ir de compras.</a></h3>
            <h3><a href="">Cargar producto.</a></h4>
            <p><a href="componentes/salir.php">Cerrar Sesion</a></p>

         <?php } else {
            ?>
        <section id="usu">
            <div class="cont">
                <div class="from-background">
                    <h4>Iniciar Sesion</h4>
                    <form action="componentes/log.php" method="POST">
                        <input type="text" name="usuario" placeholder="Usuario"><p></p>
                        <input type="password" name="pass" placeholder="Contraseña"><p></p>
                        <input type="submit" value="Ingresar">
                    </form>
                    <p class="sign-up-divider">o iniciar con</p>
                    <div class="social-media">
                        <ul class="social-media-icons">
                            <li class="google"><a href="#"><i class="fab fa-google-plus-g"></i></a></li>
                            <li class="facebook"><a href="#"><i class="fab fa-facebook-f"></i></a></li>
                            <!--<li class="twitter"><a href="#"><i class="fab fa-twitter"></i></a></l>-->
                        </ul>
                    </div>
                </div>
                <div class="login">
                    <p>¿Necesitas una cuenta?<a href="#">Registrarse</a></p>
                </div>

                <?php 
                    if(isset($_GET['error'])){
                        echo "<p>Los datos ingresados son incorrectos.</p>";
                    }
                ?>

            </div>
        </section>
            <?php } ?>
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