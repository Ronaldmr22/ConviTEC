using Grafo;

public interface IPlanificadorRutas
{
    bool ExisteRuta(string origen, string destino);
    ResultadoRuta CalcularRuta(string origen, string destino);
}
