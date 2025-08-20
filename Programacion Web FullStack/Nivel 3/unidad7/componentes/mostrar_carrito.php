<table class="content-table">
	<tr>
		<td>Producto</td>
		<td>Precio</td>
		</tr>
	    <?php
            
			include_once ("recursos.php");
			$mostrarCarrito = $carrito->introducir_compra($codigo);
			for($i=0; $i<count($mostrarCarrito); $i++){
		?>
		<td>
			<?php $mostrarCarrito[$i]['codigo']; echo $mostrarCarrito[$i]['producto'];?>
		</td>
		<td>
			<?php echo $mostrarCarrito[$i]['precio'];?>
	    </td>
        <td><a href="">Quitar</a></td>
	    <?php } ?>
</table>