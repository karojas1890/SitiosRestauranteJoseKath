document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.staff-card').forEach(card => {
        card.addEventListener('click', () => {
            const nombre = card.getAttribute('data-nombre');
            const rol = parseInt(card.getAttribute('data-rol'));
            const activo = card.getAttribute('data-activo') === 'true';
            const eficiencia = card.getAttribute('data-eficiencia');
            const energia = card.getAttribute('data-energia');
            const estres = card.getAttribute('data-estres');

            let html = `<h3>Indicadores de ${nombre}</h3>`;
            html += `<p class="staff-subtitle">${rol === 2 ? 'Chef' : 'Mesero'} • ${activo ? 'Activo' : 'Inactivo'}</p>`;

            if (eficiencia && energia && estres) {
                html += generarIndicador("Eficiencia", eficiencia, "#9ACD32");
                html += generarIndicador("Energía", energia, "#FF6B6B");
                html += generarIndicador("Estrés", estres, "#FF4444");
            } else {
                html += "<p>No hay indicadores disponibles para este colaborador.</p>";
            }

            document.getElementById("indicadoresContainer").innerHTML = html;
        });
    });

    function generarIndicador(nombre, valor, color) {
        return `
        <div class="indicator">
            <label>${nombre}</label>
            <div class="progress-bar">
                <div class="progress-fill" style="width: ${valor}%; background-color: ${color};"></div>
                <span class="progress-text">${valor}%</span>
            </div>
        </div>`;
    }

    // Tabs
    document.querySelectorAll('.tab').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.tab').forEach(t => t.classList.remove('active'));
            btn.classList.add('active');

            const tab = btn.getAttribute('data-tab');

           
            document.querySelector('.chefs-tab').style.display = tab === 'chefs' ? 'block' : 'none';
            document.querySelector('.meseros-tab').style.display = tab === 'meseros' ? 'block' : 'none';
        });
    });


    // Mostrar solo los chefs al inicio
    document.querySelectorAll('.staff-card.meseros').forEach(card => card.style.display = 'none');
});
