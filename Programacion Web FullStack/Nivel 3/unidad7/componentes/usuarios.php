<?php
date_default_timezone_set('America/Argentina/Tucuman');
//$fechaHoy = date("Y-m-d");

class Usuarios{
    public $nombre;
    public $apellido;
    public $fecha_nacimiento;

    function __construct($nombre, $apellido, $fecha_nacimiento)
    {
        $this->nombre = $nombre;
        $this->apellido = $apellido;
        $this->fecha_nacimiento = $fecha_nacimiento;
    }

   private function calcular_edad(){
        $fecha_actual = new DateTime(); //Representación de la fecha y la hora.
        $fecha_nac = new DateTime($this->fecha_nacimiento); //Se declara el tiempo de la fecha de nacimiento.
        $edad = $fecha_actual->diff($fecha_nac); //Diferencia de ambos tiempos.
        return $edad->y; //el 'y' es el año devuelto en 2 digitos (la edad en este caso).
    } 
    
    public function imprime_carcteristicas(){
        $edad = $this->calcular_edad();
        echo "<p>Nombre: ".$this->nombre."</p>";
        echo "<p>Apellido: ".$this->apellido."</p>";
        echo "<p>Edad: ".$edad."</p>";
    }   
}
//header("Location: ../unidad6.php");

?>