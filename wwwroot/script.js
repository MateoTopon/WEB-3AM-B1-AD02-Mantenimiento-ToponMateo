// Esperar a que cargue toda la pagina
document.addEventListener("DOMContentLoaded", function () {

    // Buscar el mensaje enviado por el controlador
    var mensaje = document.getElementById("mensajeExito");

    // Mostrar una alerta si se guardo o elimino un registro
    if (mensaje != null) {
        alert(mensaje.textContent.trim());

        // Ocultar el mensaje verde despues de 5 segundos
        setTimeout(function () {
            mensaje.style.display = "none";
        }, 5000);
    }

});


// Preguntar antes de eliminar un mantenimiento
function confirmarEliminar() {

    return confirm("¿Desea eliminar este mantenimiento?");

}