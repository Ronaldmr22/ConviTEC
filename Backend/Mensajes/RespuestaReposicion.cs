using System.Text.Json.Serialization;
namespace Backend.Mensajes;
public class RespuestaReposicion : Mensaje
{
    public string IdReserva { get; }
    public bool Exitosa { get; }

    [JsonConstructor]
    public RespuestaReposicion(string id, string sedeOrigen, string sedeDestino, string correlationId, DateTime fecha, string idReserva, bool exitosa)
        : base(id, "RespuestaReposicion", sedeOrigen, sedeDestino, correlationId, fecha)
    {
        IdReserva = idReserva;
        Exitosa = exitosa;
    }
}