<?php 
$src_img =  imagecreatefromjpeg("imagenes/unidad4.jpg");
$alto = 150;
$ancho = 150;
$dest_img = imagecreatetruecolor($ancho, $alto);
$imagen = imagecreate($ancho, $alto);

imagecopyresized($dest_img, $src_img, 0, 0, 0, 0, $ancho, $alto, imagesx($src_img), imagesy($src_img));

imagejpeg($dest_img, "imagenes/thumb.jpg");
imagedestroy($dest_img);

?>