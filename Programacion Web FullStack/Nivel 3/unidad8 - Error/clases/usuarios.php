<?php
class registro{
    public $base;

    function __construct($baseConectada){
        $this->base = $baseConectada;
    }

    public function registrar_usuario($mail, $pass){
        $sql = $this->base->ejecutar("INSERT INTO registro VALUES ('$mail', '$pass')");
    }   

}

class log extends registro{
    public function ingresar_usuario($mail, $pass){
        $sql = $this->base->ejecutar("SELECT mail, pass FROM registro WHERE mail = '$mail' ");
        
        if($sql){
            $validar = password_verify($pass, $sql[0]['pass']);
            
            if($validar){
                $_SESSION['admin'] = $mail['mail'];
                header("Location: ../unidad8.php?usuarioExiste"); //No devuelve?
                exit();
            }
        } else {
            header("Location: ../unidad8.php?usuarioNoExiste");
            exit();
        }
    }
}
?>
