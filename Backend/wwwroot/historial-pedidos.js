const filasPedidos = document.querySelector("#filas-pedidos");
const plantillaEstado = document.querySelector("#plantilla-estado-pedido");

const estados = {
    Registrado: ["Registrado", "registrado"],
    EnReserva: ["En reserva", "en-reserva"],
    Confirmado: ["Confirmado", "confirmado"],
    EnRuta: ["En camino", "en-camino"],
    Entregado: ["Entregado", "entregado"],
    Cancelando: ["Cancelando", "en-reserva"],
    Cancelado: ["Cancelado", "cancelado"],
    Rechazado: ["Rechazado", "rechazado"]
};

const mensajeCancelacion = document.querySelector("#mensaje-cancelacion");
const nombresSedes = new Map([
    ["ALA", "Alajuela"], ["LIB", "Liberia"], ["LIM", "Limón"], ["SJO", "San José"]
]);

const moneda = new Intl.NumberFormat("es-CR", {
    style: "currency",
    currency: "CRC"
});

function mostrarMensaje(mensaje) {
    filasPedidos.replaceChildren();

    const celda = filasPedidos.insertRow().insertCell();
    celda.colSpan = 6;
    celda.textContent = mensaje;
}

async function cargarPedidos() {
    mostrarMensaje("Cargando pedidos…");

    try {
        const respuesta = await fetch("/api/pedidos");

        if (!respuesta.ok) {
            throw new Error(`GET /api/pedidos devolvió HTTP ${respuesta.status}`);
        }

        const pedidos = await respuesta.json();
        if (pedidos.length === 0) {
            mostrarMensaje("Esta sede todavía no tiene pedidos registrados.");
            return;
        }

        filasPedidos.replaceChildren();

        for (const pedido of pedidos) {
            const fila = filasPedidos.insertRow();
            fila.insertCell().textContent = pedido.idPedido;
            fila.insertCell().textContent = new Date(pedido.fecha).toLocaleString("es-CR");
            fila.insertCell().textContent = pedido.destino;

            // Reutiliza la plantilla y aplica el color según el estado de C#.
            const etiqueta = plantillaEstado.content.firstElementChild.cloneNode(true);
            const estado = estados[pedido.estado];

            etiqueta.textContent = estado?.[0] ?? "Estado desconocido";
            if (estado) {
                etiqueta.classList.add(`estado-pedido--${estado[1]}`);
            }

            fila.insertCell().append(etiqueta);
            fila.insertCell().textContent = moneda.format(pedido.montoTotal);
            const botonDetalle = document.createElement("button");
            botonDetalle.type = "button";
            botonDetalle.textContent = "Ver detalle";
            botonDetalle.addEventListener("click", () => mostrarDetalle(pedido));

            const acciones = fila.insertCell();
            acciones.append(botonDetalle);

            if (pedido.estado === "Confirmado" || pedido.estado === "Cancelando") {
                const botonCancelar = document.createElement("button");
                botonCancelar.type = "button";
                botonCancelar.textContent = pedido.estado === "Cancelando"
                    ? "Reintentar cancelación"
                    : "Cancelar pedido";
                botonCancelar.addEventListener("click", () => cancelarPedido(pedido, botonCancelar));
                acciones.append(" ", botonCancelar);
            }
        }
    } catch (error) {
        mostrarMensaje("No se pudo cargar el historial de pedidos.");
        console.error(error);
    }
}
async function cancelarPedido(pedido, boton) {
    if (boton.disabled || !window.confirm(`¿Cancelar el pedido ${pedido.idPedido}?`)) {
        return;
    }

    boton.disabled = true;
    mensajeCancelacion.textContent = `Procesando el pedido ${pedido.idPedido}…`;

    try {
        const respuesta = await fetch(
            `/api/pedidos/${encodeURIComponent(pedido.idPedido)}/cancelar`,
            { method: "POST" }
        );
        const resultado = await respuesta.json().catch(() => null);
        mensajeCancelacion.textContent = resultado?.mensaje
            ?? `El servidor devolvió HTTP ${respuesta.status}. Revisa el estado del pedido.`;
    } catch (error) {
        mensajeCancelacion.textContent = "No se pudo verificar la cancelación. Revisa el estado del pedido antes de reintentar.";
        console.error(error);
    } finally {
        await cargarPedidos();
    }
}

function mostrarDetalle(pedido) {
    const titulo = document.querySelector("#titulo-detalle");
    const motivo = document.querySelector("#motivo-rechazo");
    const filasDetalle = document.querySelector("#filas-detalle-pedido");

    titulo.textContent = `Detalle del pedido ${pedido.idPedido}`;

    const textoMotivo = pedido.motivoRechazo?.trim();
    motivo.textContent = textoMotivo ? `Motivo: ${textoMotivo}` : "";
    motivo.hidden = !textoMotivo;

    filasDetalle.replaceChildren();

    const productos = pedido.productos ?? [];

    if (productos.length === 0) {
        const celda = filasDetalle.insertRow().insertCell();
        celda.colSpan = 4;
        celda.textContent = "Este pedido no tiene productos para mostrar.";
        return;
    }

    for (const producto of productos) {
        const fila = filasDetalle.insertRow();
        fila.insertCell().textContent = producto.nombreProducto;
        fila.insertCell().textContent = producto.cantidad;
        fila.insertCell().textContent = moneda.format(producto.precioUnitario);
        const sede = producto.sedeProveedora;
        fila.insertCell().textContent = nombresSedes.get(sede) ?? sede ?? "Sin datos";
    }
}
cargarPedidos();