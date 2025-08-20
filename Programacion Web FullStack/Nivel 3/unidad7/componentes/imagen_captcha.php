<?php
session_start();

header("Content-type: image/jpeg");
$imgC = imagecreate(120, 40);
$background = imagecolorallocate($imgC, 128, 0, 255);
$txtcolor = imagecolorallocate($imgC, 155, 155, 155);
imagestring($imgC, 5, 20, 10, $_SESSION['captcha'], $txtcolor);
imagejpeg($imgC);

?>