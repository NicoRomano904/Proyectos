<?php 
$image = "../imagenes/imagen_marca.jpg";
$marcagua = "../imagenes/marca.png";

$img = imagecreatefrompng($marcagua);
$img2 = imagecreatefromjpeg($image);
//$ext = substr($image, -3);
//$ext = strtolower($ext);

/*switch ($ext) {
    case 'gif':
        $img2 = imagecreatefromgif($img);
        break;

    case 'jpg':
        $img2 = imagecreatefromjpeg($img);
        break;

    case 'png':
        $img2 = imagecreatefrompng($img);
        break;
} */

$posx = 350;
$posy = 200;

imagecopy($img2, $img, $posx, $posy, 0, 0, imagesx($img), imagesy($img)); 

/*imagecopy($img2, $img, (imagesx($img2)/2), (imagesy($img2)/2), (imagesx($img)/2), (imagesy($img)/2), imagesx($img), imagesy($img)); */ //Imagen PNG negra por motivos que desconozco

header("Content-type: image/jpeg");
imagejpeg($img2);
imagedestroy($img);
imagedestroy($img2);
?>