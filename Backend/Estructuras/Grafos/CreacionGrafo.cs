namespace GrafoConMatriz
{
    internal class Program
    {
        static void Main(string[] args)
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

        }


        public static bool ExisteRuta(int origen, int destino)
        {
            if (origen <0 || destino >= 13 || destino <0 || origen >= 13) {

                return false;
            }

            if ((origen == 0 && destino != 1) || (origen !=0 && destino == 1))
            {

                return false;
            }
            if ((origen == 1 && destino != 0) || (origen != 1 && destino == 0))
            {

                return false;
            }

            return true;
        }
        public static int[,] Dijkstra(Grafo grafo , int nodoInicial)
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
                    if (grafo.Adyacencia(actual, columna) != 0) // buscamos los nodos adyacentes al nodo actual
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
        public class ResultadoRuta
        {
            public int[] Camino;      // nodos del recorrido, de origen a destino
            public int Tiempo;        // tiempo mínimo total
            public bool Existe;       // false si no hay ruta

            public ResultadoRuta()
            {
                Camino = new int[0];
                Tiempo = 0;
                Existe = false;
            }
        }
        public static ResultadoRuta CalcularRuta(Grafo grafo, int origen, int destino)
        {
         

            ResultadoRuta resultado = new ResultadoRuta();

            if (origen < 0 || origen >= 13 || destino < 0 || destino >= 13)
            {
                
                return resultado;
            }

      
            int[,] tabla = Dijkstra(grafo, origen);

    
          
            if (tabla[destino, 1] == int.MaxValue)
            {   
                return resultado;
            }

          


            int cantidad = 1;
            int nodo = destino;

            while (nodo != origen)
            {
                int anterior = tabla[nodo, 2];

                nodo = anterior;
                cantidad++;

            }


            // 2) Llenar el arreglo desde el final hacia el inicio
  
            int[] camino = new int[cantidad];
            nodo = destino;
            for (int i = cantidad - 1; i >= 0; i--)
            {
                camino[i] = nodo;

                nodo = tabla[nodo, 2];
            }



            resultado.Camino = camino;
            resultado.Tiempo = tabla[destino, 1];
            resultado.Existe = true;

            return resultado;
        }

    }
}
// me dice que no encuentra el metodo Dijkstra en el contexto actual
