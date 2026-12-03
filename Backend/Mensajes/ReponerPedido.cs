using System.Text.Json.Serialization;
namespace Backend.Mensajes;
public class ReponerPedido : Mensaje
{
    public string IdPedido { get; }
    public string IdReserva { get; }
    public string CodigoProducto { get; }
    public int Cantidad { get; }

    [JsonConstructor]
    public ReponerPedido(string id, string sedeOrigen, string sedeDestino, string correlationId, DateTime fecha, string idPedido, string idReserva, string codigoProducto, int cantidad)
        : base(id, "ReponerPedido", sedeOrigen, sedeDestino, correlationId, fecha)
    {
        if (string.IsNullOrWhiteSpace(idPedido) ||
            string.IsNullOrWhiteSpace(idReserva) ||
            string.IsNullOrWhiteSpace(codigoProducto) ||
            cantidad <= 0)
        {
            throw new ArgumentException(
                "Los datos de la reposición no son válidos.");
        }

        IdPedido = idPedido;
        IdReserva = idReserva;
        CodigoProducto = codigoProducto;
        Cantidad = cantidad;
    }
}