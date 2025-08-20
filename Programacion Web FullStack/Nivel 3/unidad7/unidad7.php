<!DOCTYPE html>
<html lang="es">
<head>
	<meta charset="utf-8">
	<meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <link rel="stylesheet" href="estilos.css">
</head>
 
<body>
 
<div class="container">
	<header>
		<h1>Programación en PHP y MySQL - Nivel Avanzado</h1>
	

	<nav>
		<?php include("botonera.php"); ?>
	</nav>
	</header>
	<section>
		<h2>Compras</h2>
	</section>
	<section>
		<?php
			include ("recursos.php");
		?>
		<table class="content-table">
			<tr>
				<td>Codigo</td>
				<td>Producto</td>
				<td>Descripcion</td>
				<td>Precio</td>
				<!--<td colspan="2">Administrador</td>-->
				<td>Comprar</td>
			</tr>
			<?php
			$mostrarProductos = $producto->listar_Productos();
			for($i=0; $i<count($mostrarProductos); $i++){
			?>
				<tr>
					<td>
						<?php echo $mostrarProductos[$i]['codigo'];?>
					</td>
					<td>
						<?php echo $mostrarProductos[$i]['producto'];?>
					</td>
					<td>
						<?php echo $mostrarProductos[$i]['descripcion'];?>
					</td>
					<td>
						$<?php echo $mostrarProductos[$i]['precio'];?>
					</td>
					<!--<td><a href="modificar.php?cod=<?php //echo $mostrarProductos[$i]['codigo'];?>">Modificar</a></td>
					<td><a href="eliminar.php?cod=<?php //echo $mostrarProductos[$i]['codigo'];?>">Eliminar</a></td>-->
					<td><a href="añadirCompra.php?cod=<?php echo $mostrarProductos[$i]['codigo'];?>&&prod=<?php echo $mostrarProductos[$i]['producto'];?>&&des=<?php echo $mostrarProductos[$i]['descripcion'];?>&&prec=<?php echo $mostrarProductos[$i]['precio'];?>">Añadir al carrito</a></td>
				</tr>
   			<?php } ?>
		</table>
  </section>
	<aside class="aside2">
		<!--<p>Agregar producto:</p>
		<form action="componentes/compras.php" method="POST">
			<<input type="number" name="codigo" min="1017" placeholder="Codigo" required>
			<input type="text" name="producto" placeholder="Producto" required>
			<textarea type="text" name="descripcion" placeholder="Descripcion" cols="21" rows="5" required></textarea>
			<input type="number" name="precio" min="0" placeholder="Precio" required>
			<input type="submit">
		</form>
		<?php 
		/*if(isset($_GET['ok'])){
			echo "<p>El producto se cargo correctamente.</p>";
		} */
		?> -->
		<table class="aside-table">
			<tr>
			<td>Producto</td>
			<td>Precio</td>
			</tr>
			<?php				
				$mostrarCarrito = $carrito->listar_compra();
				for($i=0; $i<count($mostrarCarrito); $i++){
			?>
			<td>
				<?php echo $mostrarCarrito[$i]['producto'];?>
			</td>
			<td>
				$<?php echo $mostrarCarrito[$i]['precio'];?>
			</td>
			<td><a href="quitar.php?prod=<?php echo $mostrarCarrito[$i]['producto'];?>&&prec=<?php echo $mostrarCarrito[$i]['precio'];?>">Quitar</a></td>
	    <?php } ?>
		</table>
		<?php 
			//include("componentes/mostrar_carrito.php");
		?>
  </aside>
  
	<footer>
		<a href="https://site.elearning-total.com/courses/?com=lb">Programación en PHP y MySQL - Nivel Avanzado</a>
	</footer>
 
</div>
</body>
</html>