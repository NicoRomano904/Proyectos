<?php
    class producto{
        public $base;

    function __construct($baseConectada){
        $this->base = $baseConectada;
    }

    public function insertar_productos($codigo, $producto, $descripcion, $precio){
        $sql = $this->base->ejecutar("INSERT INTO productos VALUES (DEFAULT, '$codigo', '$producto', '$descripcion', $precio)");
    }

    public function listar_Productos(){
        $sql = $this->base->ejecutar("SELECT * FROM productos");
        return $sql;
    }

    public function modificarProducto($precio, $codigo){
        $sql = $this->base->ejecutar("UPDATE productos SET precio = $precio WHERE codigo = $codigo");
        return $sql;
    }

    public function eliminarProducto($codigo){
        $sql = $this->base->ejecutar("DELETE FROM productos WHERE codigo = $codigo");
        return $sql;
    }
}

class carrito extends producto{

    public function introducir_compra($codigo, $producto, $descripcion, $precio){
        $sql = $this->base->ejecutar("INSERT INTO compras VALUES(DEFAULT, $codigo, '$producto', '$descripcion', $precio)");
        return $sql;
    }
    public function listar_compra(){
        $sql = $this->base->ejecutar("SELECT producto, precio FROM compras");
        return $sql;
    }
    public function eliminar_compra($producto, $precio){
        $sql = $this->base->ejecutar("DELETE FROM compras WHERE producto = '$producto' AND precio = $precio");
        return $sql;
    }
    
}
?>