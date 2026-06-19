// Variable global para controlar la instancia de la gráfica y evitar el error "canvas already in use"
let instanciaGrafica = null;

// =========================
// AUXILIAR: CONFIGURAR CABECERAS Y LIMPIAR TABLA
// =========================
function configurarTabla(titulo, columnas) {
    const txtTitulo = document.getElementById("tituloResultado");
    if (txtTitulo) txtTitulo.innerText = titulo;

    const cabecera = document.getElementById("cabeceraTabla");
    const cuerpo = document.getElementById("cuerpoTabla");

    if (cabecera) {
        cabecera.innerHTML = `<tr>${columnas.map(col => `<th>${col}</th>`).join("")}</tr>`;
    }
    if (cuerpo) cuerpo.innerHTML = "";

    return cuerpo;
}

// =========================
// CARGA INICIAL: RESUMEN TARJETAS
// =========================
async function cargarResumen() {
    try {
        const respuesta = await fetch("/api/Cartera/resumen");
        if (!respuesta.ok) throw new Error("Error en API Resumen: " + respuesta.status);

        const datos = await respuesta.json();

        // Soporta tanto minúsculas (camelCase) como mayúsculas (PascalCase)
        const totalClientes = datos.totalClientes ?? datos.TotalClientes ?? 0;
        const totalDeuda = datos.totalDeuda ?? datos.TotalDeuda ?? 0;
        const morosos = datos.morosos ?? datos.Morosos ?? 0;

        document.getElementById("totalClientes").innerText = totalClientes;
        document.getElementById("totalDeuda").innerText =
            "$ " + totalDeuda.toLocaleString('es-CO', { minimumFractionDigits: 2 });
        document.getElementById("morosos").innerText = morosos;

    } catch (error) {
        console.error("Error cargando resumen:", error);
    }
}

// =========================
// BOTÓN: TODOS
// =========================
async function cargarTodos() {
    try {
        const res = await fetch("/api/Cartera/todos");
        if (!res.ok) throw new Error("Error API " + res.status);
        const data = await res.json();

        const cuerpo = configurarTabla("Cartera General de Clientes", ["Identificación", "Nombre", "Estado de Cuenta", "Deuda Total"]);
        if (!cuerpo) return;

        if (data.length === 0) {
            cuerpo.innerHTML = `<tr><td colspan="4" class="text-center text-muted py-3">No hay clientes registrados.</td></tr>`;
            return;
        }

        data.forEach(item => {
            const identificacion = item.identificacion ?? item.Identificacion ?? "N/A";
            const nombre = item.nombre ?? item.Nombre ?? "Sin Nombre";
            const estado = item.estadoCartera ?? item.EstadoCartera ?? "SIN ESTADO";
            const deuda = item.deuda ?? item.Deuda ?? 0;

            cuerpo.innerHTML += `
                <tr>
                    <td><strong>${identificacion}</strong></td>
                    <td>${nombre}</td>
                    <td><span class="badge bg-primary">${estado}</span></td>
                    <td class="text-end fw-bold">$ ${deuda.toLocaleString('es-CO', { minimumFractionDigits: 2 })}</td>
                </tr>`;
        });

    } catch (error) {
        console.error("Error cargando todos:", error);
    }
}

// =========================
// BOTÓN: MOROSOS
// =========================
async function cargarMorosos() {
    try {
        const res = await fetch("/api/Cartera/morosos");
        if (!res.ok) throw new Error("Error API " + res.status);
        const data = await res.json();

        const cuerpo = configurarTabla("Listado de Clientes Morosos", ["Identificación", "Nombre Cliente", "Estado", "Monto Pendiente"]);
        if (!cuerpo) return;

        if (data.length === 0) {
            cuerpo.innerHTML = `<tr><td colspan="4" class="text-center text-success fw-bold py-3">🎉 Al día: No se registran clientes morosos.</td></tr>`;
            return;
        }

        data.forEach(item => {
            const identificacion = item.identificacion ?? item.Identificacion ?? "N/A";
            const nombre = item.nombre ?? item.Nombre ?? "Sin Nombre";
            const estado = item.estadoCartera ?? item.EstadoCartera ?? "MOROSO";
            const deuda = item.deuda ?? item.Deuda ?? 0;

            cuerpo.innerHTML += `
                <tr class="table-danger">
                    <td><strong>${identificacion}</strong></td>
                    <td>${nombre}</td>
                    <td><span class="badge bg-danger">${estado}</span></td>
                    <td class="text-end fw-bold text-danger">$ ${deuda.toLocaleString('es-CO', { minimumFractionDigits: 2 })}</td>
                </tr>`;
        });

    } catch (error) {
        console.error("Error cargando morosos:", error);
    }
}

// =========================
// BOTÓN: ESTADÍSTICAS
// =========================
async function cargarEstadisticas() {
    try {
        const res = await fetch("/api/Cartera/estadisticas");
        if (!res.ok) throw new Error("Error API " + res.status);
        const data = await res.json();

        const cuerpo = configurarTabla("Estadísticas de Cartera por Estado", ["Clasificación de Estado", "Número de Clientes", "Volumen de Deuda"]);
        if (!cuerpo) return;

        if (data.length === 0) {
            cuerpo.innerHTML = `<tr><td colspan="3" class="text-center text-muted py-3">Sin datos estadísticos vigentes.</td></tr>`;
            return;
        }

        data.forEach(item => {
            const estado = item.estado ?? item.Estado ?? "SIN ESTADO";
            const cantidad = item.cantidadClientes ?? item.CantidadClientes ?? 0;
            const totalDeuda = item.totalDeuda ?? item.TotalDeuda ?? 0;

            cuerpo.innerHTML += `
                <tr>
                    <td><span class="fw-semibold text-uppercase text-secondary">${estado}</span></td>
                    <td class="text-center"><span class="badge bg-dark px-3">${cantidad}</span></td>
                    <td class="text-end fw-bold text-primary">$ ${totalDeuda.toLocaleString('es-CO', { minimumFractionDigits: 2 })}</td>
                </tr>`;
        });

    } catch (error) {
        console.error("Error cargando estadísticas:", error);
    }
}

// =========================
// BOTÓN: TOP DEUDORES
// =========================
async function cargarTop() {
    try {
        const res = await fetch("/api/Cartera/topdeudores");
        if (!res.ok) throw new Error("Error API " + res.status);
        const data = await res.json();

        const cuerpo = configurarTabla("Top de Mayores Deudores", ["Ranking", "Nombre del Cliente", "Cartera Total Vencida"]);
        if (!cuerpo) return;

        if (data.length === 0) {
            cuerpo.innerHTML = `<tr><td colspan="3" class="text-center text-muted py-3">No hay registros de deudores.</td></tr>`;
            return;
        }

        data.forEach((item, index) => {
            const nombre = item.nombre ?? item.Nombre ?? "Sin Nombre";
            const deuda = item.deuda ?? item.Deuda ?? 0;

            cuerpo.innerHTML += `
                <tr>
                    <td class="text-center fw-bold text-muted" style="width: 15%;"># ${index + 1}</td>
                    <td>${nombre}</td>
                    <td class="text-end fw-bold text-danger">$ ${deuda.toLocaleString('es-CO', { minimumFractionDigits: 2 })}</td>
                </tr>`;
        });

    } catch (error) {
        console.error("Error cargando top deudores:", error);
    }
}

// =========================
// RENDERIZADO DE LA GRÁFICA
// =========================
async function cargarGrafica() {
    try {
        const respuesta = await fetch("/api/Cartera/estadisticas");
        if (!respuesta.ok) throw new Error("Error API Gráfica: " + respuesta.status);

        const datos = await respuesta.json();
        const canvas = document.getElementById("graficaEstados");

        if (!canvas) {
            console.error("Elemento Canvas 'graficaEstados' no hallado en el DOM.");
            return;
        }

        const etiquetas = datos.map(x => x.estado ?? x.Estado);
        const cantidades = datos.map(x => x.cantidadClientes ?? x.CantidadClientes);

        if (instanciaGrafica) {
            instanciaGrafica.destroy();
        }

        instanciaGrafica = new Chart(canvas, {
            type: "bar",
            data: {
                labels: etiquetas,
                datasets: [{
                    label: "Número de Clientes",
                    data: cantidades,
                    backgroundColor: [
                        'rgba(54, 162, 235, 0.75)',
                        'rgba(255, 99, 132, 0.75)',
                        'rgba(255, 206, 86, 0.75)',
                        'rgba(75, 192, 192, 0.75)'
                    ],
                    borderColor: [
                        'rgba(54, 162, 235, 1)',
                        'rgba(255, 99, 132, 1)',
                        'rgba(255, 206, 86, 1)',
                        'rgba(75, 192, 192, 1)'
                    ],
                    borderWidth: 1.5
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: {
                            stepSize: 1
                        }
                    }
                }
            }
        });

    } catch (error) {
        console.error("ERROR EN PROCESAMIENTO DE GRÁFICA:", error);
    }
}

// =========================
// EXPOSICIÓN GLOBAL
// =========================
window.cargarTodos = cargarTodos;
window.cargarMorosos = cargarMorosos;
window.cargarEstadisticas = cargarEstadisticas;
window.cargarTop = cargarTop;

// =========================
// CARGA AL INICIALIZAR EL SITIO
// =========================
document.addEventListener("DOMContentLoaded", () => {
    cargarResumen();
    cargarGrafica();
});