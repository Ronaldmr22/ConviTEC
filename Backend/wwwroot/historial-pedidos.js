const filasPedidos = document.querySelector("#filas-pedidos");
const plantillaEstado = document.querySelector("#plantilla-estado-pedido");

const estados = {
    Registrado: ["Registrado", "registrado"],
    EnReserva: ["En reserva", "en-reserva"],
    Confirmado: ["Confirmado", "confirmado"],
    Entregado: ["Entregado", "entregado"],
    Cancelado: ["Cancelado", "cancelado"],
    Rechazado: ["Rechazado", "rechazado"],
    EnRuta: ["En camino", "en-camino"]
};

const nombresSedes = new Map([
    ["ALA", "Alajuela"],
    ["LIB", "Liberia"],
    ["LIM", "Limón"],
    ["SJO", "San José"]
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

fila.insertCell().append(botonDetalle);
        }
    } catch (error) {
        mostrarMensaje("No se pudo cargar el historial de pedidos.");
        console.error(error);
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
        const codigoSede = producto.sedeProveedora;
        fila.insertCell().textContent = nombresSedes.get(codigoSede) ?? codigoSede ?? "Sin datos";
    }
}
cargarPedidos();