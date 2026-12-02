const estado = document.querySelector("#estado");
const tabla = document.querySelector("#tabla-inventario");
const cuerpoTabla = document.querySelector("#productos");

const formatoPrecio = new Intl.NumberFormat("es-CR", {
    style: "currency",
    currency: "CRC"
});

function agregarFormulario(fila, producto) {
    const formulario = document.createElement("form");
    const cantidad = document.createElement("input");
    cantidad.type = "number";
    cantidad.min = "1";
    cantidad.max = "2147483647";
    cantidad.step = "1";
    cantidad.required = true;
    cantidad.setAttribute("aria-label", `Unidades para ${producto.nombre}`);

    const boton = document.createElement("button");
    boton.type = "submit";
    boton.textContent = "Agregar";
    formulario.append(cantidad, boton);
    fila.insertCell().append(formulario);

    formulario.addEventListener("submit", async evento => {
        evento.preventDefault();
        if (boton.disabled || !formulario.reportValidity()) {
            return;
        }

        const unidades = cantidad.valueAsNumber;
        boton.disabled = true;
        try {
            const respuesta = await fetch(
                `/api/inventario/${encodeURIComponent(producto.codigo)}/agregar`,
                {
                    method: "PATCH",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ cantidad: unidades })
                }
            );

            if (!respuesta.ok) {
                estado.textContent = `No se pudo agregar stock a ${producto.nombre} (HTTP ${respuesta.status}). Verifica el inventario antes de reintentar.`;
                return;
            }

            const actualizado = await respuesta.json();
            fila.cells[4].textContent = actualizado.cantidad;
            fila.cells[5].textContent = actualizado.cantidad - actualizado.cantidadReservada;
            cantidad.value = "";
            estado.textContent = `Se sumaron ${unidades} unidades a ${producto.nombre}.`;
        } catch (error) {
            estado.textContent = "No se pudo verificar la operación. Recarga el inventario antes de reintentar.";
            console.error(error);
        } finally {
            boton.disabled = false;
        }
    });
}

async function cargarInventario() {
    try {
        const respuesta = await fetch("/api/inventario");

        if (!respuesta.ok) {
            throw new Error(`HTTP ${respuesta.status}`);
        }

        const productos = await respuesta.json();

        if (productos.length === 0) {
            estado.textContent = "La sede no tiene productos registrados.";
            return;
        }

        for (const producto of productos) {
            const fila = cuerpoTabla.insertRow();
            const disponible = producto.cantidad - producto.cantidadReservada;
            const valores = [
                producto.codigo,
                producto.nombre,
                producto.categoria,
                formatoPrecio.format(producto.precio),
                producto.cantidad,
                disponible
            ];

            for (const valor of valores) {
                fila.insertCell().textContent = valor;
            }

            agregarFormulario(fila, producto);
        }

        tabla.hidden = false;
        estado.textContent = `Productos registrados: ${productos.length}`;
    } catch (error) {
        estado.textContent = "No se pudo cargar el inventario de la sede.";
        console.error(error);
    }
}

cargarInventario();