<?php
    include("usuarios.php");

   /* if($_POST){
        $usuarios = new Usuarios($_POST['nombre'], $_POST['apellido'], $_POST['fecha_nacimiento']);
    } */ //No sé como hacer para devolverlo al HTML
    
    $usuarios = new Usuarios('Nicolás', 'Romano', '2003-06-04');
    $usuarios->imprime_carcteristicas();

?>