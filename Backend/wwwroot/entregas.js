const filasEntregas = document.querySelector("#filas-entregas");

function mostrarMensajeEntregas(mensaje) {
    filasEntregas.replaceChildren();

    const celda = filasEntregas.insertRow().insertCell();
    celda.colSpan = 4;
    celda.textContent = mensaje;
}

async function cargarEntregasPendientes() {
    mostrarMensajeEntregas("Cargando entregas pendientes…");

    try {
        const respuesta = await fetch("/api/pedidos/pendientes");

        if (!respuesta.ok) {
            throw new Error(`GET /api/pedidos/pendientes devolvió HTTP ${respuesta.status}`);
        }

        const pendientes = await respuesta.json();

        if (pendientes.length === 0) {
            mostrarMensajeEntregas("Esta sede no tiene entregas pendientes.");
            return;
        }

        filasEntregas.replaceChildren();

        for (const pedido of pendientes) {
            // Una fila por producto mantiene su cantidad en la misma línea.
            for (const producto of pedido.productos) {
                const fila = filasEntregas.insertRow();
                fila.insertCell().textContent = pedido.idPedido;
                fila.insertCell().textContent = pedido.destino;
                fila.insertCell().textContent = producto.nombreProducto;
                fila.insertCell().textContent = producto.cantidad;
            }
        }
    } catch (error) {
        mostrarMensajeEntregas("No se pudieron cargar las entregas pendientes.");
        console.error(error);
    }
}

cargarEntregasPendientes();