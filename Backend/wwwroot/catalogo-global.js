const estado = document.querySelector("#estado");
const tabla = document.querySelector("#tabla-global");
const cuerpoTabla = document.querySelector("#registros-globales");
const sedes = ["ALA", "LIB", "LIM", "SJO"];

async function consultarJson(url) {
    const respuesta = await fetch(url);

    if (!respuesta.ok) {
        throw new Error(`HTTP ${respuesta.status}`);
    }

    return respuesta.json();
}

async function cargarCatalogoGlobal() {
    try {
        const [registros, productosLocales] = await Promise.all([
            consultarJson("/api/inventario-global"),
            consultarJson("/api/productos").catch(error => {
                console.error("No se pudieron consultar los nombres locales.", error);
                return [];
            })
        ]);

        if (registros.length === 0) {
            estado.textContent = "Esta sede todavía no tiene registros del catálogo global.";
            return;
        }

        const nombres = new Map(productosLocales.map(producto => [producto.codigo, producto.nombre]));
        const productos = new Map();

        for (const registro of registros) {
            if (!productos.has(registro.codigoProducto)) {
                productos.set(registro.codigoProducto, new Map());
            }

            if (registro.nombreProducto) {
                nombres.set(registro.codigoProducto, registro.nombreProducto);
            }

            productos.get(registro.codigoProducto).set(registro.codigoSede, registro.cantidadDisponible);
        }

        const codigos = [...productos.keys()].sort((a, b) => a.localeCompare(b, "es"));
        for (const codigo of codigos) {
            const disponibilidades = productos.get(codigo);
            const fila = cuerpoTabla.insertRow();

            fila.insertCell().textContent = nombres.get(codigo) ?? "Nombre sin datos";
            fila.insertCell().textContent = codigo;
            for (const sede of sedes) {
                fila.insertCell().textContent = disponibilidades.get(sede) ?? "Sin datos";
            }
        }

        tabla.hidden = false;
        estado.textContent = `Productos del catálogo: ${productos.size}`;
    } catch (error) {
        estado.textContent = "No se pudo cargar el catálogo global.";
        console.error(error);
    }
}

cargarCatalogoGlobal();