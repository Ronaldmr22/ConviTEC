using System;
using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace Backend.Servicios
{
    public class RelojSimulado
    {
        private readonly DateTimeOffset inicioReal;
        private readonly DateTime inicioVirtual;
        private readonly int minutosPorSegundo;

        public RelojSimulado(IConfiguration configuracion)
        {
            string fechaReal = configuracion[
                "RelojSimulado:InicioReal"]
                ?? throw new Exception(
                    "No se configuró InicioReal.");

            string fechaVirtual = configuracion[
                "RelojSimulado:InicioVirtual"]
                ?? throw new Exception(
                    "No se configuró InicioVirtual.");

            inicioReal = DateTimeOffset.Parse(
                fechaReal,
                CultureInfo.InvariantCulture);

            inicioVirtual = DateTime.Parse(
                fechaVirtual,
                CultureInfo.InvariantCulture);

            minutosPorSegundo = configuracion.GetValue<int>(
                "RelojSimulado:MinutosPorSegundo");

            if (minutosPorSegundo <= 0)
            {
                throw new Exception(
                    "MinutosPorSegundo debe ser mayor que cero.");
            }
        }

        public DateTime ObtenerFechaHora()
        {
            TimeSpan tiempoTranscurrido =
                DateTimeOffset.UtcNow - inicioReal;

            if (tiempoTranscurrido.TotalSeconds < 0)
            {
                return inicioVirtual;
            }

            double minutosSimulados =
                tiempoTranscurrido.TotalSeconds *
                minutosPorSegundo;

            return inicioVirtual.AddMinutes(
                minutosSimulados);
        }

        public int ObtenerVelocidad()
        {
            return minutosPorSegundo;
        }
    }
}