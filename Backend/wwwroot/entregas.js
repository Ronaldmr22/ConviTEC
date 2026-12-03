const filasEntregas = document.querySelector("#filas-entregas");
const estadoSalida = document.querySelector("#estado-salida");
const horaSimulada = document.querySelector("#hora-simulada");
const vistaPrevia = document.querySelector("#vista-previa-ruta");
const trayectoPedido = document.querySelector("#trayecto-pedido");
const tiempoRuta = document.querySelector("#tiempo-ruta");

let ultimaTabla;
let consultaRuta = 0;

async function consultarJson(url) {
    const respuesta = await fetch(url, { cache: "no-store" });

    if (!respuesta.ok) {
        throw new Error(`${url} devolvió HTTP ${respuesta.status}`);
    }

    return respuesta.json();
}

function mostrarMensajeEntregas(mensaje) {
    filasEntregas.replaceChildren();

    const celda = filasEntregas.insertRow().insertCell();
    celda.colSpan = 5;
    celda.textContent = mensaje;
}

async function consultarRutaPendiente(pedido) {
    const consulta = ++consultaRuta;
    vistaPrevia.hidden = false;
    trayectoPedido.textContent = `Consultando ruta para ${pedido.idPedido}…`;
    tiempoRuta.textContent = "";
    try {
        const sede = await consultarJson("/api/sede");
        const parametros = new URLSearchParams({
            origen: sede.codigo,
            destino: pedido.destino
        });
        const ruta = await consultarJson(`/api/distribucion/probar-ruta?${parametros}`);

        // Una respuesta anterior no debe reemplazar la ruta seleccionada.
        if (consulta !== consultaRuta) {
            return;
        }

        if (!ruta.alcanzable) {
            trayectoPedido.textContent = "El destino no es alcanzable desde esta sede.";
            return;
        }

        trayectoPedido.textContent = ruta.recorrido.join(" → ");
        tiempoRuta.textContent = `${pedido.idPedido} · Tiempo estimado: ${ruta.tiempoMinutos} min`;
    } catch (error) {
        if (consulta === consultaRuta) {
            trayectoPedido.textContent = "No se pudo consultar la ruta del pedido.";
        }
        console.error(error);
    }
}

async function cargarEntregasPendientes() {
    try {
        const pendientes = await consultarJson("/api/pedidos/pendientes");
        const tablaActual = JSON.stringify(pendientes);

        // Conserva las filas y el foco si los pedidos siguen iguales.
        if (tablaActual === ultimaTabla) {
            return;
        }

        if (pendientes.length === 0) {
            mostrarMensajeEntregas("Esta sede no tiene entregas pendientes.");
        } else {
            filasEntregas.replaceChildren();

            for (const pedido of pendientes) {
                for (const [indice, producto] of pedido.productos.entries()) {
                    const fila = filasEntregas.insertRow();
                    fila.insertCell().textContent = pedido.idPedido;
                    fila.insertCell().textContent = pedido.destino;
                    fila.insertCell().textContent = producto.nombreProducto;
                    fila.insertCell().textContent = producto.cantidad;

                    if (indice === 0) {
                        const boton = document.createElement("button");
                        boton.type = "button";
                        boton.textContent = "Ver ruta";
                        boton.setAttribute("aria-label", `Ver ruta de ${pedido.idPedido}`);
                        boton.addEventListener("click", () => consultarRutaPendiente(pedido));

                        const celdaRuta = fila.insertCell();
                        celdaRuta.rowSpan = pedido.productos.length;
                        celdaRuta.append(boton);
                    }
                }
            }
        }

        ultimaTabla = tablaActual;
    } catch (error) {
        ultimaTabla = undefined;
        mostrarMensajeEntregas("No se pudieron cargar las entregas pendientes.");
        console.error(error);
    }
}

async function cargarEstadoDistribucion() {
    try {
        const estado = await consultarJson("/api/distribucion/estado");
        const mensaje = estado.salidaActiva ? "Salida activa." : "Sin salida activa.";

        if (estadoSalida.textContent !== mensaje) {
            estadoSalida.textContent = mensaje;
        }
    } catch (error) {
        estadoSalida.textContent = "No se pudo consultar el estado de la salida.";
        console.error(error);
    }
}

async function actualizarDistribucion() {
    await Promise.all([cargarEstadoDistribucion(), cargarEntregasPendientes()]);
    setTimeout(actualizarDistribucion, 5000);
}

async function actualizarRelojSimulado() {
    try {
        const reloj = await consultarJson("/api/reloj");
        horaSimulada.textContent = reloj.hora;
    } catch (error) {
        horaSimulada.textContent = "No disponible";
        console.error(error);
    } finally {
        setTimeout(actualizarRelojSimulado, 1000);
    }
}

actualizarDistribucion();
actualizarRelojSimulado();