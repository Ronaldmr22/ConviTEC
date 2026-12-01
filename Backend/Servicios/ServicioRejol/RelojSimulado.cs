using System;

namespace Backend.Servicios
{
    public class RelojSimulado
    {
        private readonly object bloqueo = new object();
        private DateTime fechaHoraVirtual;
        private bool pausado = false;
        private const int MinutosPorSegundo = 10;

        public RelojSimulado()
        {
            fechaHoraVirtual = new DateTime(2026, 12, 1, 10, 0, 0);
        }

        public DateTime ObtenerFechaHora()
        {
            lock (bloqueo)
            {
                return fechaHoraVirtual;
            }
        }

        public bool EstaPausado()
        {
            lock (bloqueo)
            {
                return pausado;
            }
        }

        public void Pausar()
        {
            lock (bloqueo)
            {
                pausado = true;
            }
        }

        public void Reanudar()
        {
            lock (bloqueo)
            {
                pausado = false;
            }
        }

        public void AvanzarUnSegundo()
        {
            lock (bloqueo)
            {
                if (pausado)
                    return;

                fechaHoraVirtual = fechaHoraVirtual.AddMinutes(MinutosPorSegundo);
            }
        }

        public void EstablecerFechaHora(DateTime nuevaFechaHora)
        {
            lock (bloqueo)
            {
                fechaHoraVirtual = nuevaFechaHora;
            }
        }
    }
}