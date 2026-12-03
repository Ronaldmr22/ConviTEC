using System;
using System.Threading;
using System.Threading.Tasks;
using Backend.Pedidos;
using Grafo;
using Microsoft.Extensions.Hosting;

namespace Backend.Servicios
{
    public class AutomatizadorDistribucion
    {
        private readonly ServicioDistribucion distribucion;
        private readonly IPlanificadorRutas planificador;
        private readonly RelojSimulado reloj;
        private readonly IHostApplicationLifetime aplicacion;

        private readonly object bloqueo = new object();
        private bool procesando = false;

        public AutomatizadorDistribucion(ServicioDistribucion distribucion, IPlanificadorRutas planificador, RelojSimulado reloj, IHostApplicationLifetime aplicacion)
        {
            this.distribucion = distribucion;
            this.planificador = planificador;
            this.reloj = reloj;
            this.aplicacion = aplicacion;
        }

        public void EjecutarSalida(DateTime fecha, int hora)
        {
            lock (bloqueo)
            {
                if (procesando || distribucion.HaySalidaActiva())
                {
                    Console.WriteLine("[DISTRIBUCION] Ya existe una salida activa.");
                    return;
                }
                procesando = true;
            }

            // Iniciar el recorrido sin detener el reloj.
            _ = Task.Run(async () =>
            {
                try
                {
                    await ProcesarSalidaAsync(fecha, hora, aplicacion.ApplicationStopping);
                }
                catch (OperationCanceledException)
                {
                    Console.WriteLine("[DISTRIBUCION] Recorrido interrumpido.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[DISTRIBUCION] Error: {ex.Message}");
                }
                finally
                {
                    lock (bloqueo)
                    {
                        procesando = false;
                    }
                }
            });
        }

        private async Task ProcesarSalidaAsync(DateTime fecha, int hora, CancellationToken cancelacion)
        {
            cancelacion.ThrowIfCancellationRequested();

            distribucion.IniciarSalida(fecha, hora);

            Console.WriteLine($"[DISTRIBUCION] Iniciando salida de las {hora}:00");

            int entregas = 0;

            while (!cancelacion.IsCancellationRequested)
            {
                Pedido? pedido = distribucion.ObtenerSiguienteEntrega();

                if (pedido == null)
                {
                    break;
                }

                string origen = distribucion.ObtenerUbicacionActual();
                string destino = pedido.GetDestino();

                ResultadoRuta ruta = planificador.CalcularRuta(origen, destino);

                if (!ruta.EsAlcanzable || ruta.TiempoTotal < 0)
                {
                    throw new InvalidOperationException($"No existe una ruta válida hacia {destino}.");
                }

                DateTime horaLlegada = reloj.ObtenerFechaHora().AddMinutes(ruta.TiempoTotal);

                Console.WriteLine($"[VEHICULO] Viajando de {origen} a {destino}");

                Console.WriteLine($"[VEHICULO] Tiempo: {ruta.TiempoTotal} minutos");

                Console.WriteLine($"[VEHICULO] Llegada prevista: {horaLlegada:HH:mm}");

                // Esperar hasta que transcurra el tiempo virtual.
                while (reloj.ObtenerFechaHora() < horaLlegada)
                {
                    await Task.Delay(100, cancelacion);
                }

                cancelacion.ThrowIfCancellationRequested();

                distribucion.RegistrarEntrega(pedido);
                entregas++;

                Console.WriteLine($"[DISTRIBUCION] Pedido entregado: {pedido.GetId()}");
            }

            cancelacion.ThrowIfCancellationRequested();

            distribucion.FinalizarSalida();

            Console.WriteLine($"[DISTRIBUCION] Recorrido finalizado. Entregas: {entregas}");
        }
    }
}