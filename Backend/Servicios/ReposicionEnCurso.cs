using Backend.Mensajes;
public class ReposicionEnCurso
{
    private readonly string correlationId;
    private readonly string idReserva;
    private readonly string sedeEsperada;

    private readonly TaskCompletionSource<bool> completado = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

    public ReposicionEnCurso(string correlationId, string idReserva, string sedeEsperada)
    {
        this.correlationId = correlationId;
        this.idReserva = idReserva;
        this.sedeEsperada = sedeEsperada;
    }

    public string GetCorrelationId()
    {
        return correlationId;
    }

    public string GetSedeEsperada()
    {
        return sedeEsperada;
    }

    public Task<bool> Tarea
    {
        get { return completado.Task; }
    }

    public bool RegistrarRespuesta(RespuestaReposicion respuesta)
    {
        if (respuesta.GetCorrelationId() != correlationId ||
            respuesta.IdReserva != idReserva ||
            respuesta.GetSedeOrigen() != sedeEsperada)
        {
            return false;
        }

        completado.TrySetResult(respuesta.Exitosa);
        return true;
    }

    public void Cerrar()
    {
        completado.TrySetResult(false);
    }
}
