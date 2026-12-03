using System;
using Backend.Pedidos;
using Backend.Models;
using Backend.Persistencia;
namespace Backend.Servicios
{
    public class ServicioDistribucion
    {
        private readonly IPlanificadorRutas planificador;
        private string ubicacionActual;
        private readonly IRepositorioPedidos repositorio;
        private readonly string sedeOrigen;
        private DateTime fechaSalidas = DateTime.MinValue;
        private bool primeraSalidaRealizada = false;
        private bool segundaSalidaRealizada = false;
        private bool salidaActiva = false;
        private int tiempoTotalRecorrido = 0;
        private readonly RecorridosJson recorridosJson;
        private int horaSalidaActual = 0;
        private int cantidadEntregas = 0;
        private readonly ServicioPedidos servicioPedidos;
        private readonly VentasService ventasService;
        private ListaEnlazada pedidosDelVehiculo = new ListaEnlazada();
        public ServicioDistribucion(IPlanificadorRutas planificador, IRepositorioPedidos repositorio, ServicioPedidos servicioPedidos, string sedeOrigen, string rutaDatos, VentasService ventasService)
        {
            this.planificador = planificador;
            this.repositorio = repositorio;
            this.servicioPedidos = servicioPedidos;
            this.ventasService = ventasService;
            this.sedeOrigen = sedeOrigen;
            this.ubicacionActual = sedeOrigen;
            this.recorridosJson = new RecorridosJson(rutaDatos);
        }

        public string ObtenerUbicacionActual()
        {
            return ubicacionActual;
        }
        public int ObtenerTiempoTotalRecorrido()
        {
            return tiempoTotalRecorrido;
        }

        public Pedido? ObtenerSiguienteEntrega()
        {
            if (!salidaActiva)
            {
                throw new InvalidOperationException("No se pueden calcular entregas sin una salida activa.");
            }

            Pedido? siguiente = null;
            int menorTiempo = int.MaxValue;

            for (Nodo? nodo = pedidosDelVehiculo.GetHead();
                nodo != null;
                nodo = nodo.GetNext())
            {
                Pedido pedido = (Pedido)nodo.GetData();

                if (pedido.GetEstado() != EstadoPedido.EnRuta)
                {
                    continue;
                }

                var resultado = planificador.CalcularRuta(ubicacionActual, pedido.GetDestino());

                if (!resultado.EsAlcanzable || resultado.TiempoTotal < 0)
                {
                    continue;
                }

                if (resultado.TiempoTotal < menorTiempo)
                {
                    menorTiempo = resultado.TiempoTotal;
                    siguiente = pedido;
                }
            }

            return siguiente;
        }

        public void RegistrarEntrega(Pedido pedido)
        {
            if (!salidaActiva)
                throw new InvalidOperationException("No se puede registrar una entrega sin una salida activa.");

            if (pedido == null)
                throw new ArgumentNullException(nameof(pedido));

            if (pedido.GetEstado() != EstadoPedido.EnRuta)
            {
                throw new InvalidOperationException("Solo se pueden entregar pedidos que están en ruta.");
            }

            Pedido? siguiente = ObtenerSiguienteEntrega();

            if (siguiente == null)
                throw new InvalidOperationException("No existe una siguiente entrega disponible.");

            if (siguiente.GetId() != pedido.GetId())
                throw new InvalidOperationException("El pedido indicado no corresponde a la siguiente entrega.");

            var resultadoRuta = planificador.CalcularRuta(ubicacionActual, pedido.GetDestino());
            if (!resultadoRuta.EsAlcanzable || resultadoRuta.TiempoTotal < 0)
            {
                throw new InvalidOperationException(
                    "No existe una ruta válida para realizar la entrega.");
            }

            LineaVenta[] productosVenta = Array.Empty<LineaVenta>();

            pedido.GetLineas().Recorrer(dato =>
            {
                LineaPedido linea = (LineaPedido)dato;
                var producto = linea.GetProducto();

                Array.Resize(ref productosVenta, productosVenta.Length + 1);

                productosVenta[^1] = new LineaVenta(
                    producto.GetCodigo(),
                    producto.GetNombre(),
                    linea.GetCantidad(),
                    linea.GetPrecioUnitario()
                );
            });

            Venta venta = new Venta(
                pedido.GetId(),
                sedeOrigen,
                DateTimeOffset.Now,
                resultadoRuta.TiempoTotal,
                productosVenta
            );
            
            Venta? ventaExistente = ventasService.ObtenerVentaPorPedido(pedido.GetId());

            if (ventaExistente == null)
            {
                // El pedido todavía no tiene venta.
                bool registrada = ventasService.RegistrarVenta(venta);

                if (!registrada)
                {
                    throw new InvalidOperationException("La venta fue registrada simultáneamente. " + "Se requiere revisar el pedido.");
                }
                Console.WriteLine($"[VENTAS] Venta registrada: {pedido.GetId()}");
            }
            else
            {
                // Comprobar que la venta existente corresponde al pedido que estamos recuperando.
                if (ventaExistente.CodigoSede != sedeOrigen ||
                    ventaExistente.Productos.Length != productosVenta.Length ||
                    ventaExistente.MontoTotal != venta.MontoTotal)
                {
                    throw new InvalidOperationException("La venta existente no coincide con el pedido.");
                }

                for (int i = 0; i < productosVenta.Length; i++)
                {
                    LineaVenta actual = productosVenta[i];
                    LineaVenta registrada = ventaExistente.Productos[i];

                    if (actual.CodigoProducto != registrada.CodigoProducto ||
                        actual.Cantidad != registrada.Cantidad ||
                        actual.PrecioUnitario != registrada.PrecioUnitario)
                    {
                        throw new InvalidOperationException("Los productos de la venta no coinciden.");
                    }
                }
                Console.WriteLine($"[VENTAS] Venta existente recuperada: {pedido.GetId()}");
            }


            pedido.CambiarEstado(EstadoPedido.Entregado);
            repositorio.Guardar(pedido);
            tiempoTotalRecorrido += resultadoRuta.TiempoTotal;
            ubicacionActual = pedido.GetDestino();
            cantidadEntregas++;
        }

        public void IniciarSalida(DateTime fecha, int horaSalida)
        {
            if (horaSalida != 11 && horaSalida != 15)
            {
                throw new ArgumentException("Las salidas permitidas son a las 11:00 y 15:00.");
            }

            if (salidaActiva)
            {
                throw new InvalidOperationException("Ya existe un recorrido en ejecución.");
            }

            // Comprobar si la salida ya fue guardada anteriormente.
            RegistroRecorrido[] recorridosGuardados = recorridosJson.Cargar();

            foreach (RegistroRecorrido recorrido in recorridosGuardados)
            {
                if (recorrido.Fecha.Date == fecha.Date && recorrido.HoraSalida == horaSalida)
                {
                    throw new InvalidOperationException(
                        $"La salida de las {horaSalida}:00 " +
                        $"del {fecha:dd/MM/yyyy} ya fue realizada.");
                }
            }


            // Reiniciar el control al comenzar un nuevo día.
            if (fechaSalidas.Date != fecha.Date)
            {
                fechaSalidas = fecha.Date;
                primeraSalidaRealizada = false;
                segundaSalidaRealizada = false;
            }

            if (horaSalida == 11)
            {
                if (primeraSalidaRealizada)
                    throw new InvalidOperationException(
                        "La salida de las 11:00 ya fue iniciada.");

                primeraSalidaRealizada = true;
            }
            else
            {
                if (segundaSalidaRealizada)
                    throw new InvalidOperationException(
                        "La salida de las 15:00 ya fue iniciada.");

                segundaSalidaRealizada = true;
            }

            ubicacionActual = sedeOrigen;
            tiempoTotalRecorrido = 0;
            cantidadEntregas = 0;
            horaSalidaActual = horaSalida;

            // Crear una lista enlazada para los pedidos
            // que llevará el vehículo en esta salida.
            pedidosDelVehiculo = new ListaEnlazada();
            lock (servicioPedidos.CandadoEstados)
            {
            // Obtener la cola de pedidos pendientes.
            Cola pendientes = servicioPedidos.ObtenerPendientes();
            
            // Seleccionar los pedidos confirmados y también los que quedaron
            // EnRuta de una salida que no terminó (por ejemplo, si la sede se
            // reinició a media ruta). Como aquí no hay ninguna salida activa,
            // un pedido EnRuta solo puede venir de una salida interrumpida.
            for (Nodo? nodo = pendientes.GetHead();
                nodo != null;
                nodo = nodo.GetNext())
            {
                Pedido pedido = (Pedido)nodo.GetData();

                if (pedido.GetEstado() == EstadoPedido.Confirmado ||
                    pedido.GetEstado() == EstadoPedido.EnRuta)
                {
                    pedidosDelVehiculo.AgregarDato(pedido);
                }
            }

            // Marcar como EnRuta los pedidos cargados y guardar el nuevo estado en JSON.
            pedidosDelVehiculo.Recorrer(dato =>
            {
                Pedido pedido = (Pedido)dato;

                if (pedido.GetEstado() == EstadoPedido.EnRuta)
                {
                    Console.WriteLine(
                        $"[DISTRIBUCION] Pedido {pedido.GetId()} recuperado de una salida interrumpida.");
                    return;
                }

                pedido.CambiarEstado(EstadoPedido.EnRuta);
                repositorio.Guardar(pedido);

                Console.WriteLine(
                    $"[DISTRIBUCION] Pedido {pedido.GetId()} ahora está EnRuta.");
            });

            salidaActiva = true;
            }
        }

        public void FinalizarSalida()
        {
            if (!salidaActiva)
            {
                throw new InvalidOperationException(
                    "No hay un recorrido activo.");
            }

            RegistroRecorrido recorrido = new RegistroRecorrido
            {
                SedeOrigen = sedeOrigen,
                Fecha = fechaSalidas,
                HoraSalida = horaSalidaActual,
                TiempoTotal = tiempoTotalRecorrido,
                UbicacionFinal = ubicacionActual,
                CantidadEntregas = cantidadEntregas
            };

            recorridosJson.Guardar(recorrido);

            salidaActiva = false;
        }

        public bool HaySalidaActiva()
        {
            return salidaActiva;
        }

    }
}
