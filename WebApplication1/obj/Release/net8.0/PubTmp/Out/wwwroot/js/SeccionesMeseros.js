document.addEventListener("DOMContentLoaded", async function () {
    const contenedor = document.getElementById("areasContainer");

    try {
        //esto debe ir dentro del fetch
        //local:'/Gerente/GetSeccionesConMesas'
        //https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Gerente/GetSeccionesConMesas
        const response = await fetch('https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Gerente/GetSeccionesConMesas', {
            method: 'GET',
            credentials: 'include' 
        });

        const secciones = await response.json();

        secciones.forEach(seccion => {
            const areaCard = document.createElement("div");
            areaCard.className = "area-card";

            const mesasHtml = seccion.mesas.map(mesa => `
        <div class="table-item">
            Mesa ${mesa.idMesa}<br>${mesa.mesero ? "Asignado a: " + mesa.mesero.nombreCompleto : "Sin asignar"}
        </div>
    `).join("");

            const meserosAsignados = seccion.mesas
                .filter(m => m.mesero)
                .map(m => m.mesero.nombreCompleto);

            const meseroFinal = meserosAsignados.length > 0
                ? [...new Set(meserosAsignados)].join(", ") // evitar duplicados
                : "Sin Asignar";

            areaCard.innerHTML = `
        <div class="area-header">
            <span class="area-icon">🏢</span>
            <div>
                <h3>${seccion.nombre}</h3>
                <p>Mesas: ${seccion.mesas.length}</p>
            </div>
        </div>
        <div class="tables-grid">
            ${mesasHtml}
        </div>
        <div class="${meseroFinal === "Sin Asignar" ? "unassigned-waiter" : "assigned-waiter"}">
            Mesero Asignado: ${meseroFinal}
        </div>
    `;

            contenedor.appendChild(areaCard);
        });


    } catch (error) {
        console.error("Error al cargar las secciones:", error);
    }
});
