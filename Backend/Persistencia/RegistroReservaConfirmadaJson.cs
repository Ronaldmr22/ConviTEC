namespace Backend.Persistencia;
public class RegistroReservaConfirmadaJson
{
    public string IdReserva { get; set; } = "";
    public string IdPedido { get; set; } = "";
    public string CodigoProducto { get; set; } = "";
    public int Cantidad { get; set; }
    public string SedeSolicitante { get; set; } = "";
    public bool Devuelta { get; set; } = false;
}