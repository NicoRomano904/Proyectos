<?php 
class carrito{
    public $base;

    function __construct($baseConectada){
        $this->base = $baseConectada;
    }

    public function introducir_compra($codigo){
        $sql = $this->base->ejecutar("SELECT producto, precio FROM productos WHERE codigo = $codigo");
        return $sql;
    }
    public function eliminar_compra(){
        $sql = $this->base->ejecutar("");
        return $sql;
    }
    
    public function listar_compra(){
        $sql = $this->base->ejecutar("");
        return $sql;
    }
}
?>
