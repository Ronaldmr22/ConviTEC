const filasEntregas = document.querySelector("#filas-entregas");
const filasRecorrido = document.querySelector("#filas-recorrido");
const botonRecorrido = document.querySelector("#calcular-recorrido");
const botonConfirmar = document.querySelector("#confirmar-entrega");
const mensajeEntrega = document.querySelector("#mensaje-entrega");
const estadoSalida = document.querySelector("#estado-salida");
const ubicacionActual = document.querySelector("#ubicacion-actual");
const siguienteDestino = document.querySelector("#siguiente-destino");
const tiempoTotal = document.querySelector("#tiempo-total");
const tiempoEstimado = document.querySelector("#tiempo-estimado-ruta");

let rutaDisponible = null;
let confirmandoEntrega = false;
let consultaEstado = Promise.resolve();

function mostrarMensajeTabla(filas, columnas, mensaje) {
    filas.replaceChildren();

    const celda = filas.insertRow().insertCell();
    celda.colSpan = columnas;
    celda.textContent = mensaje;
}

async function consultarJson(url) {
    const respuesta = await fetch(url);

    if (!respuesta.ok) {
        throw new Error(`${url} devolvió HTTP ${respuesta.status}`);
    }

    return respuesta.json();
}

async function cargarEntregasPendientes() {
    try {
        const pendientes = await consultarJson("/api/pedidos/pendientes");

        if (pendientes.length === 0) {
            mostrarMensajeTabla(
                filasEntregas, 4, "Esta sede no tiene entregas pendientes."
            );
            return;
        }

        filasEntregas.replaceChildren();

        for (const pedido of pendientes) {
            for (const producto of pedido.productos) {
                const fila = filasEntregas.insertRow();
                fila.insertCell().textContent = pedido.idPedido;
                fila.insertCell().textContent = pedido.destino;
                fila.insertCell().textContent = producto.nombreProducto;
                fila.insertCell().textContent = producto.cantidad;
            }
        }
    } catch (error) {
        mostrarMensajeTabla(
            filasEntregas, 4, "No se pudieron cargar las entregas pendientes."
        );
        console.error(error);
    }
}

function actualizarRutaDisponible(origen, destino, idPedido) {
    const nuevaRuta = origen && destino && idPedido
        ? { origen, destino, idPedido }
        : null;

    if (rutaDisponible?.origen === nuevaRuta?.origen &&
        rutaDisponible?.destino === nuevaRuta?.destino &&
        rutaDisponible?.idPedido === nuevaRuta?.idPedido) {
        return;
    }

    rutaDisponible = nuevaRuta;
    botonRecorrido.disabled = !rutaDisponible;
    botonConfirmar.disabled = !rutaDisponible || confirmandoEntrega;
    tiempoEstimado.textContent = "";
    mostrarMensajeTabla(filasRecorrido, 2, "Sin recorrido para mostrar.");
}

async function cargarEstadoDistribucion() {
    try {
        const estado = await consultarJson("/api/distribucion/estado");

        estadoSalida.textContent = estado.salidaActiva
            ? "Salida activa"
            : "Sin salida activa";
        ubicacionActual.textContent = estado.ubicacionActual;
        tiempoTotal.textContent = `${estado.tiempoTotalRecorrido} min`;

        if (!estado.salidaActiva) {
            siguienteDestino.textContent = "—";
            actualizarRutaDisponible();
            return;
        }

        try {
            const siguiente = await consultarJson("/api/distribucion/siguiente");
            siguienteDestino.textContent =
                siguiente.destino ?? "No hay entregas disponibles";

            actualizarRutaDisponible(
                estado.ubicacionActual,
                siguiente.destino,
                siguiente.id
            );
        } catch (error) {
            siguienteDestino.textContent = "No se pudo consultar el siguiente destino.";
            actualizarRutaDisponible();
            console.error(error);
        }
    } catch (error) {
        estadoSalida.textContent = "No se pudo consultar el estado de la salida.";
        ubicacionActual.textContent = "—";
        siguienteDestino.textContent = "—";
        tiempoTotal.textContent = "—";
        actualizarRutaDisponible();
        console.error(error);
    }
}

async function calcularRecorrido() {
    const ruta = rutaDisponible;

    if (!ruta) {
        return;
    }

    botonRecorrido.disabled = true;
    tiempoEstimado.textContent = "";
    mostrarMensajeTabla(filasRecorrido, 2, "Calculando recorrido…");

    try {
        const parametros = new URLSearchParams({
            origen: ruta.origen,
            destino: ruta.destino
        });
        const resultado = await consultarJson(`/api/distribucion/probar-ruta?${parametros}`);

        // Descarta la respuesta si cambió la siguiente entrega.
        if (rutaDisponible !== ruta) {
            return;
        }

        if (!resultado.alcanzable) {
            mostrarMensajeTabla(filasRecorrido, 2, "El destino no es alcanzable.");
            return;
        }

        filasRecorrido.replaceChildren();

        for (const [indice, ubicacion] of resultado.recorrido.entries()) {
            const fila = filasRecorrido.insertRow();
            fila.insertCell().textContent = indice + 1;
            fila.insertCell().textContent = ubicacion;
        }

        tiempoEstimado.textContent =
            `Tiempo estimado hasta el siguiente destino: ${resultado.tiempoMinutos} min`;
    } catch (error) {
        if (rutaDisponible === ruta) {
            mostrarMensajeTabla(filasRecorrido, 2, "No se pudo calcular el recorrido.");
        }
        console.error(error);
    } finally {
        if (rutaDisponible === ruta) {
            botonRecorrido.disabled = false;
        }
    }
}

async function confirmarEntrega() {
    const idPedido = rutaDisponible?.idPedido;

    if (!idPedido || confirmandoEntrega) {
        return;
    }

    confirmandoEntrega = true;
    botonConfirmar.disabled = true;
    mensajeEntrega.textContent = `Confirmando la entrega de ${idPedido}…`;

    try {
        // Deja terminar la consulta de estado que ya esté en curso.
        await consultaEstado;

        if (rutaDisponible?.idPedido !== idPedido) {
            mensajeEntrega.textContent = "La siguiente entrega cambió. Revisa el destino.";
            return;
        }

        const respuesta = await fetch(
            `/api/distribucion/entregar/${encodeURIComponent(idPedido)}`,
            { method: "POST" }
        );

        if (respuesta.ok) {
            actualizarRutaDisponible();
            mensajeEntrega.textContent = `Pedido ${idPedido} entregado correctamente.`;
        } else {
            const resultado = await respuesta.json().catch(() => null);
            mensajeEntrega.textContent =
                resultado?.error ?? "No se pudo confirmar la entrega.";
        }
    } catch (error) {
        mensajeEntrega.textContent =
            "No se pudo verificar el resultado. Revisa el historial antes de reintentar.";
        console.error(error);
    } finally {
        await cargarEntregasPendientes();
        await cargarEstadoDistribucion();
        confirmandoEntrega = false;
        botonConfirmar.disabled = !rutaDisponible;
    }
}

async function actualizarEstadoDistribucion() {
    if (!confirmandoEntrega) {
        consultaEstado = cargarEstadoDistribucion();
        await consultaEstado;
    }

    setTimeout(actualizarEstadoDistribucion, 5000);
}

botonRecorrido.disabled = true;
botonConfirmar.disabled = true;

botonRecorrido.addEventListener("click", calcularRecorrido);
botonConfirmar.addEventListener("click", confirmarEntrega);

cargarEntregasPendientes();
actualizarEstadoDistribucion();