function infCurso()
{
    var secInfo = document.getElementById('cont_js')
    secInfo.style.display = 'block'

    var curso = 'Información del cursado'
    

    var nombre = prompt('Ingrese nombre completo: ')
    alert('Bienvenido ' + nombre)
   

    var unidadTotal = 12
    var unidadCursada = prompt('¿En cuál unidad se encuentra en este momento?')
    var unidadRestante = unidadTotal - unidadCursada

    var codigo = prompt('¿Qué lenguaje de programación le gustaría dominar?')

    var unidadFacil = prompt('¿Qué unidad le resultó más facil?')

    var unidadDificil = prompt('¿Qué unidad le resultó más dificil?')

    secInfo.innerHTML = '<h2>'+curso+'</h2><p>Nombre del estudiante: ' + nombre + '</p><p>Unidades totales del curso actual: ' + unidadTotal + '</p><p>Unidades cursadas del curso actual: ' + unidadCursada + '</p><p>Unidades restantes del curso actual: ' + unidadRestante + '</p><p>Codigo a dominar: ' + codigo + '</p><p>Unidad más facil para el usuario: ' + unidadFacil + '</p><p>Unidad más dificil para el usuario: ' + unidadDificil + '</p>'
    // No encontre otro metodo para que escriba los "<p>", al hacerlo de uno borra cada linea de HTML


    var finalizado = false
}