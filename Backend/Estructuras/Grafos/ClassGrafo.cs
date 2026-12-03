using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GrafoConMatriz
{

    public class AristaJson
    {
        public int Origen { get; set; }
        public int Destino { get; set; }
        public int Peso { get; set; }
    }

    public class GrafoJson
    {
        public int Nodos { get; set; }
        public AristaJson[] Aristas { get; set; } = new AristaJson[0];
    }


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
        public static Grafo CargarDesdeJson(string ruta)
        {
            if (!File.Exists(ruta))
                throw new FileNotFoundException("No se encontró el archivo JSON.", ruta);

            string json = File.ReadAllText(ruta);
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            GrafoJson datos = JsonSerializer.Deserialize<GrafoJson>(json, opciones);

            if (datos == null || datos.Nodos <= 0)
                throw new InvalidDataException("El JSON no tiene un número de nodos válido.");

            Grafo grafo = new Grafo(datos.Nodos);

            for (int i = 0; i < datos.Aristas.Length; i++)
            {
                AristaJson a = datos.Aristas[i];

                if (a.Origen < 0 || a.Origen >= datos.Nodos ||
                    a.Destino < 0 || a.Destino >= datos.Nodos)
                    throw new InvalidDataException(
                        "Arista fuera de rango: " + a.Origen + " - " + a.Destino);

                grafo.AdicionarArista(a.Origen, a.Destino, a.Peso);
            }
            return grafo;
        }

    }
        }

    

