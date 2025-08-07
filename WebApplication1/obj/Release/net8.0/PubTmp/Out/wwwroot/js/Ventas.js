document.addEventListener("DOMContentLoaded", () => {
    const tabs = document.querySelectorAll(".sales-view .tab");
    tabs.forEach(tab => {
        tab.addEventListener("click", () => {
            tabs.forEach(t => t.classList.remove("active"));
            tab.classList.add("active");
            const periodo = tab.getAttribute("data-tab");
            cargarDatos(periodo);
        });
    });

    let chartInstance;

    function cargarDatos(periodo) {
        //host: https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Gerente/ObtenerDatosVentas?periodo=${periodo}
        //local: /Gerente/ObtenerDatosVentas?periodo=${periodo}
        fetch(`https://tiusr24pl.cuc-carrera-ti.ac.cr/jokave/Gerente/ObtenerDatosVentas?periodo=${periodo}`)
            .then(response => response.json())
            .then(data => {

                document.getElementById("totalVentas").textContent = `₡${data.totalVentas.toLocaleString()}`;
                document.getElementById("ordenesProcesadas").textContent = data.ordenesProcesadas;
                document.getElementById("promedioFactura").textContent = `₡${data.promedioFactura.toFixed(2)}`;


                const labels = data.ventasPorProducto.map(v => v.nombre);
                const cantidades = data.ventasPorProducto.map(v => Number(v.cantidad));

                if (chartInstance) {
                    chartInstance.destroy();
                }

                const ctx = document.getElementById('salesChart').getContext('2d');
                chartInstance = new Chart(ctx, {
                    type: 'doughnut',
                    data: {
                        labels: labels,
                        datasets: [{
                            data: cantidades,
                            backgroundColor: generarColores(cantidades.length),
                        }]
                    },
                    options: {
                        responsive: true,
                        plugins: {
                            legend: {
                                display: true,
                                position: 'bottom'
                            }
                        }
                    }
                });

                // Actualiza leyenda
                const legendContainer = document.getElementById('chartLegend');
                legendContainer.innerHTML = '';
                labels.forEach((label, i) => {
                    const color = chartInstance.data.datasets[0].backgroundColor[i];
                    const legendItem = document.createElement('div');
                    legendItem.classList.add('legend-item');
                    legendItem.innerHTML = `<span class="legend-color" style="background-color: ${color};"></span> <span>${label}</span>`;
                    legendContainer.appendChild(legendItem);
                });
            })
            .catch(err => console.error(err));
    }

    function generarColores(n) {
        const palette = ['#2196F3', '#4CAF50', '#FF9800', '#FF5722', '#9C27B0', '#00BCD4', '#E91E63', '#FFC107', '#8BC34A', '#795548'];
        return palette.slice(0, n);
    }

    // Carga inicial periodo semanal
    cargarDatos('semanal');
});