using System;
using System.Collections.Generic;
using System.Text;

namespace GrafoConMatriz
{
    
        public class Grafo
        {
            private int[,] MatrizAdyacencia;
            private int nodos;
            public Grafo(int nodos)
            {
                this.nodos = nodos;
                MatrizAdyacencia = new int[nodos, nodos]; // Creamos matriz cuadrada porque es nodos por nodos,obvio
            }
            public void AdicionarArista(int nodo1, int nodo2, int peso)
            {
                MatrizAdyacencia[nodo1, nodo2] = peso; //Agregamos la arista en la matriz de adyacencia
                MatrizAdyacencia[nodo2, nodo1] = peso; //Se agrega dos veces porque es un grafo no dirigido
            }
            public int Adyacencia(int fila, int columna)
            {
                return MatrizAdyacencia[fila, columna];
            }
            public void MostrarMatriz()
            {
                for (int i = 0; i < nodos; i++)
                {
                    for (int j = 0; j < nodos; j++)
                    {
                        Console.Write(MatrizAdyacencia[i, j] + " ");
                    }
                    Console.WriteLine();
                Console.WriteLine("------");
            }
            }
        }

    }

