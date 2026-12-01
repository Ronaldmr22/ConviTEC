using System;
using Backend.Pedidos;
namespace Backend.Servicios
{
    public class AutomatizadorDistribucion
    {
        private readonly ServicioDistribucion distribucion;
        private readonly object bloqueo = new object();

        public AutomatizadorDistribucion(ServicioDistribucion distribucion)
        {
            this.distribucion = distribucion;
        }

        public void EjecutarSalida(DateTime fecha, int hora)
        {
            lock (bloqueo)
            {
                if (distribucion.HaySalidaActiva())
                {
                    Console.WriteLine(
                        "[DISTRIBUCION] Ya existe una salida activa.");
                    return;
                }

                Console.WriteLine(
                    $"[DISTRIBUCION] Iniciando salida de las {hora}:00");

                distribucion.IniciarSalida(fecha, hora);

                try
                {
                    int entregas = 0;

                    while (true)
                    {
                        Pedido? pedido =
                            distribucion.ObtenerSiguienteEntrega();

                        if (pedido == null)
                        {
                            break;
                        }

                        Console.WriteLine(
                            $"[DISTRIBUCION] Entregando pedido {pedido.GetId()}");

                        distribucion.RegistrarEntrega(pedido);
                        entregas++;
                    }

                    distribucion.FinalizarSalida();

                    Console.WriteLine(
                        $"[DISTRIBUCION] Recorrido finalizado. Entregas: {entregas}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"[DISTRIBUCION] Error: {ex.Message}");

                    // No marcamos como finalizada una salida
                    // que pudo quedar parcialmente procesada.
                    throw;
                }
            }
        }
    }
}