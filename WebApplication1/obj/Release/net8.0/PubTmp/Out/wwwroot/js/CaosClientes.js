function actualizarEmergencias() {
    //host: 'https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Caos/CaosCliente'
    //local: 'https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Caos/CaosCliente'
    fetch('/Caos/CaosCliente', {
        method: 'GET',
        credentials: 'include'
    })
        .then(res => res.json())
        .then(data => {
            const statusDiv = document.getElementById('emergency-status');
            if (!data || data.length === 0) {
                statusDiv.textContent = "No hay emergencias activas.";
                return;
            }

            
            const mensajes = data.map(e => `${e.Tipo}: ${e.Descripcion}`);
            statusDiv.innerHTML = mensajes.join("<br>");
        })
        .catch(err => {
            mostrarModal("Error al obtener emergencias:", err);
        });
}

actualizarEmergencias();


setInterval(actualizarEmergencias, 10000);