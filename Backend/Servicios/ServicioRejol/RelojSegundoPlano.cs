using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Backend.Servicios
{
    public class RelojSegundoPlano : BackgroundService
    {
        private readonly RelojSimulado reloj;
        private readonly AutomatizadorDistribucion automatizador;

        public RelojSegundoPlano(RelojSimulado reloj, AutomatizadorDistribucion automatizador)
        {
            this.reloj = reloj;
            this.automatizador = automatizador;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using PeriodicTimer temporizador = new PeriodicTimer(TimeSpan.FromSeconds(1));

            // Hora actual al iniciar esta sede.
            DateTime horaAnterior = reloj.ObtenerFechaHora();
            try
            {
                while (await temporizador.WaitForNextTickAsync(stoppingToken))
                {
                    DateTime horaActual = reloj.ObtenerFechaHora();

                    Console.WriteLine($"[RELOJ] {horaActual:dd/MM/yyyy HH:mm}");

                    RevisarSalidas(horaAnterior, horaActual);

                    horaAnterior = horaActual;
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                Console.WriteLine("[RELOJ] Simulación detenida.");
            }
        }

        private void RevisarSalidas(DateTime anterior, DateTime actual)
        {
            DateTime dia = anterior.Date;

            while (dia <= actual.Date)
            {
                DateTime salidaManana = dia.AddHours(11);
                DateTime salidaTarde = dia.AddHours(15);

                if (anterior < salidaManana &&
                    actual >= salidaManana)
                {
                    EjecutarSalidaSegura(dia, 11);
                }

                if (anterior < salidaTarde &&
                    actual >= salidaTarde)
                {
                    EjecutarSalidaSegura(dia, 15);
                }

                dia = dia.AddDays(1);
            }
        }

        private void EjecutarSalidaSegura(DateTime fecha, int hora)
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