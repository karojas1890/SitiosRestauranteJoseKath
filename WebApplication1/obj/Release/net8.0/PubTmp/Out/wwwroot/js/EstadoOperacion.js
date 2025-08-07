let cerrandoSesion = false;

function verificarEstadoOperacion() {
    // https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Auth/ObtenerEstadoOperacion
    fetch(' https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Auth/ObtenerEstadoOperacion')
        .then(response => response.json())
        .then(data => {
            if ((data.estado === 2 || data.estado === 3) && !cerrandoSesion) {
                cerrandoSesion = true;
                mostrarModal("La operación fue destruida o termino el tiempo de la operacion. Cerrando sesión...");
                // https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Auth/Logout
                setTimeout(() => {
                    window.location.href = '/Auth/Logout';
                }, 3000);
            }
        })
        .catch(error => {
            console.error("Error al consultar el estado de la operación:", error);
        });
}

setInterval(verificarEstadoOperacion, 5000);
