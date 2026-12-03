using System;

namespace Backend.Models
{
    public class RegistroRecorrido
    {
        public string SedeOrigen { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public int HoraSalida { get; set; }
        public int TiempoTotal { get; set; }
        public string UbicacionFinal { get; set; } = string.Empty;
        public int CantidadEntregas { get; set; }
    }
}