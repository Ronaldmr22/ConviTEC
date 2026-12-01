namespace GrafoConMatriz
{
    public class AlgoritmosGrafo
    {
        static void Main(string[] args)
        {
            Grafo convitec = CrearGrafo();

            convitec.MostrarMatriz();

            int[,] resultado = Djikstra(convitec, 2);
            MostrarTabla(resultado);
        }

        public static Grafo CrearGrafo()
        {
            Grafo convitec = new Grafo(13);

            convitec.AdicionarArista(0, 1, 45);
            convitec.AdicionarArista(2, 3, 49);
            convitec.AdicionarArista(2, 4, 105);
            convitec.AdicionarArista(2, 5, 15);
            convitec.AdicionarArista(3, 4, 40);
            convitec.AdicionarArista(2, 6, 20);
            convitec.AdicionarArista(6, 8, 70);
            convitec.AdicionarArista(8, 11, 35);
            convitec.AdicionarArista(11, 12, 60);
            convitec.AdicionarArista(12, 9, 130);
            convitec.AdicionarArista(9, 10, 20);
            convitec.AdicionarArista(7, 10, 40);
            convitec.AdicionarArista(6, 7, 41);
            convitec.AdicionarArista(9, 8, 90);
            convitec.AdicionarArista(5, 6, 35);

            return convitec;
        }

        public static int[,] Djikstra(Grafo grafo, int nodoInicial)
        {
            int[,] tabla = new int[13,3];
            int actual = 0;

            for (int i = 0; i < 13; i++)
            {
                tabla[i, 0] = 0; // 0 = no visitado, 1 = visitado
                tabla[i, 1] = int.MaxValue; // Distancia inicial infinita
                tabla[i, 2] = -1; // Nodo anterior
            }
            tabla[nodoInicial, 1] = 0;
            tabla[nodoInicial, 2] = nodoInicial;

            actual = nodoInicial;
            do
            {
                tabla[actual, 0] = 1; // Marcar como visitado
                for (int columna = 0; columna < 13; columna++)
                {
                    if (grafo.Adyacencia(actual, columna) > 0 && tabla[columna, 0] == 0) // buscamos los nodos adyacentes al nodo actual
                    {
                        int distancia = grafo.Adyacencia(actual, columna) + tabla[actual, 1];//establecemos distancia
                        if (distancia < tabla[columna, 1])  // colocamos distancia 
                        {
                            tabla[columna, 1] = distancia;
                            tabla[columna, 2] = actual; // colocamos el nodo anterior
                        }
                    }
                }
                int indiceMinimo = -1;
                int distanciaMinima = int.MaxValue;

                for (int i = 0; i < 13; i++)
                {
                    if (tabla[i, 0] == 0 && tabla[i, 1] < distanciaMinima) // si no ha sido visitado y su distancia es menor a la minima
                    {
                        distanciaMinima = tabla[i, 1];
                        indiceMinimo = i;
                    }
                }
                actual = indiceMinimo; // actualizamos el nodo actual al nodo con la distancia minima


            } while (actual != -1);
            return tabla;      
        }
        public static int[] ReconstruirRuta(int[,] tabla, int origen, int destino)
        {
            int cantidadVertices = tabla.GetLength(0);

            if (origen < 0 || origen >= cantidadVertices ||
                destino < 0 || destino >= cantidadVertices)
            {
                throw new ArgumentOutOfRangeException(
                    "El origen o destino no existe en el grafo.");
            }

            // No existe un camino al destino.
            if (tabla[destino, 1] == int.MaxValue)
            {
                return new int[0];
            }

            int[] rutaInvertida = new int[cantidadVertices];
            int cantidad = 0;
            int actual = destino;

            // Retroceder utilizando el nodo anterior.
            while (actual != origen)
            {
                if (actual < 0 ||
                    actual >= cantidadVertices ||
                    cantidad >= cantidadVertices)
                {
                    return new int[0];
                }

                rutaInvertida[cantidad] = actual;
                cantidad++;

                actual = tabla[actual, 2];
            }

            rutaInvertida[cantidad] = origen;
            cantidad++;

            // Invertir el recorrido para comenzar en el origen.
            int[] recorrido = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                recorrido[i] = rutaInvertida[cantidad - 1 - i];
            }

            return recorrido;
        }

        public static void MostrarTabla(int[,] pTabla)
        {
            int n = 0;

            for (n = 0; n < pTabla.GetLength(0); n++)
            {
                Console.WriteLine("{0}-> {1}\t{2}\t{3}", n, pTabla[n, 0], pTabla[n, 1], pTabla[n, 2]);
            }

            Console.WriteLine("------");
        }
    }
}
