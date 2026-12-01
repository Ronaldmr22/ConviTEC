using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Backend.Servicios
{
    public class ServicioRelojSegundoPlano : BackgroundService
    {
        private readonly RelojSimulado reloj;
        private readonly AutomatizadorDistribucion automatizador;

        public ServicioRelojSegundoPlano(RelojSimulado reloj, AutomatizadorDistribucion automatizador)
        {
            this.reloj = reloj;
            this.automatizador = automatizador;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using PeriodicTimer temporizador = new PeriodicTimer(TimeSpan.FromSeconds(1));

            try
            {
                while (await temporizador.WaitForNextTickAsync(
                    stoppingToken))
                {
                    DateTime horaAnterior = reloj.ObtenerFechaHora();

                    reloj.AvanzarUnSegundo();

                    DateTime horaActual = reloj.ObtenerFechaHora();

                    Console.WriteLine(
                        $"[RELOJ] {horaActual:dd/MM/yyyy HH:mm}");

                    RevisarSalidas(horaAnterior, horaActual);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                Console.WriteLine("[RELOJ] Simulación detenida.");
            }
        }

        private void RevisarSalidas(
            DateTime anterior,
            DateTime actual)
        {
            DateTime salidaManana =
                actual.Date.AddHours(11);

            DateTime salidaTarde =
                actual.Date.AddHours(15);

            if (anterior < salidaManana &&
                actual >= salidaManana)
            {
                EjecutarSalidaSegura(actual.Date, 11);
            }

            if (anterior < salidaTarde &&
                actual >= salidaTarde)
            {
                EjecutarSalidaSegura(actual.Date, 15);
            }
        }

        private void EjecutarSalidaSegura(
            DateTime fecha,
            int hora)
        {
            try
            {
                automatizador.EjecutarSalida(fecha, hora);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[AUTOMATIZADOR] Error en salida " +
                    $"{hora}:00: {ex.Message}");
            }
        }
    }
}