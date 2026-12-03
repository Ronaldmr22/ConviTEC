namespace Grafo
{
    public class ResultadoRuta
    {
        public bool EsAlcanzable { get; }
        public int TiempoTotal { get; }
        public string[] Recorrido { get; }

        public ResultadoRuta(bool esAlcanzable, int tiempoTotal, string[] recorrido)
        {
            EsAlcanzable = esAlcanzable;
            TiempoTotal = tiempoTotal;
            Recorrido = recorrido;
        }
    }
}
