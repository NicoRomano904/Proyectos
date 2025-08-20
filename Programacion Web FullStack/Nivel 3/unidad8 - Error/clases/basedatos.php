<?php
class BaseDatos{
    private $conexion;

    function __construct($servidor, $usuario, $password, $base)
    {
        $this->conexion = new mysqli($servidor, $usuario, $password, $base);
    }

    public function ejecutar($sql){
        $instruccion = strtoupper(substr($sql, 0, 6));
        
        $mostrar = []; // Inicializar la variable $mostrar
    
        switch($instruccion){
            case 'INSERT':
            case 'UPDATE':
            case 'DELETE':
                $consultaSQL = $this->conexion->query($sql);
                break;
            
            case 'SELECT':
                $consultaSQL = $this->conexion->query($sql);
                
                while ($listar = $consultaSQL->fetch_assoc()) {
                    $mostrar[] = $listar;
                }
                break;
                
        }
    
        return $mostrar; 
    }  
}
?>