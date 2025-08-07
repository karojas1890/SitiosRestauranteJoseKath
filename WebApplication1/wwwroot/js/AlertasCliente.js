document.addEventListener('DOMContentLoaded', () => {

    function cargarAlertasCaos() {
        //local: '/Menu/ObtenerAlertasCliente'
        //Host:'https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Menu/ObtenerAlertasCliente'
        fetch('https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Menu/ObtenerAlertasCliente')
            .then(res => res.json())
            .then(data => {
                const listaCaos = document.getElementById('lista-caos');
                const idsNuevos = data.map(c => c.id);

                // Remover elementos que ya no estÃ¡n
                Array.from(listaCaos.children).forEach(child => {
                    if (!idsNuevos.includes(child.dataset.id)) {
                        listaCaos.removeChild(child);
                    }
                });

                data.forEach(caos => {
                    let div = listaCaos.querySelector(`.alerta-caos[data-id="${caos.id}"]`);

                    if (!div) {
                        div = document.createElement('div');
                        div.classList.add('alerta-caos');
                        div.dataset.id = caos.id;
                        listaCaos.appendChild(div);
                    }

                    const nuevoHtml = `
                        <h3>${caos.nombre}</h3>
                        <p><strong>Impacto actual:</strong> ${caos.impactoActual}%</p>
                        <p><strong>Hora del suceso:</strong> ${new Date(caos.horaSuceso).toLocaleString()}</p>
                        <div>
                            <strong>Acciones disponibles:</strong>
                            <ul>
                                ${caos.acciones.map(a => `<li>${a.nombre} (impacto: ${a.efecto})</li>`).join('')}
                            </ul>
                        </div>
                    `;

                    if (div.innerHTML !== nuevoHtml) {
                        div.innerHTML = nuevoHtml;
                    }
                });

                if (data.length === 0) {
                    listaCaos.innerHTML = '<p>No hay alertas de caos activas.</p>';
                }

            })
            .catch(err => {
                console.error('Error al cargar alertas:', err);
                document.getElementById('lista-caos').innerHTML = '<p>Error al cargar alertas.</p>';
            });
    }


    cargarAlertasCaos();

    setInterval(cargarAlertasCaos, 5000);
});