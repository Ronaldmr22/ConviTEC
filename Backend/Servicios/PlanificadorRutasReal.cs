using System;
using Grafo;
using GrafoConMatriz;

namespace Backend.Servicios
{
    public class PlanificadorRutasReal : IPlanificadorRutas
    {
        private readonly GrafoConMatriz.Grafo grafo;

        private readonly string[] nombresVertices =
        {
            "Liberia",
            "Cañas",
            "Alajuela",
            "Orotina",
            "Puntarenas",
            "Heredia",
            "San José",
            "Cartago",
            "Guápiles",
            "Turrialba",
            "Paraíso",
            "Siquirres",
            "Limón"
        };

        public PlanificadorRutasReal()
        {
            grafo = AlgoritmosGrafo.CrearGrafo();
        }

        public bool ExisteRuta(string origen, string destino)
        {
            return CalcularRuta(origen, destino).EsAlcanzable;
        }

        public ResultadoRuta CalcularRuta(
            string origen,
            string destino)
        {
            int indiceOrigen = ObtenerIndice(origen);
            int indiceDestino = ObtenerIndice(destino);

            if (indiceOrigen == -1 || indiceDestino == -1)
            {
                return new ResultadoRuta(
                    false,
                    -1,
                    new string[0]
                );
            }

            int[,] tabla = AlgoritmosGrafo.Djikstra(
                grafo,
                indiceOrigen
            );

            if (tabla[indiceDestino, 1] == int.MaxValue)
            {
                return new ResultadoRuta(
                    false,
                    -1,
                    new string[0]
                );
            }

            int[] indicesRuta = AlgoritmosGrafo.ReconstruirRuta(
                tabla,
                indiceOrigen,
                indiceDestino
            );

            if (indicesRuta.Length == 0)
            {
                return new ResultadoRuta(
                    false,
                    -1,
                    new string[0]
                );
            }

            string[] recorrido = new string[indicesRuta.Length];

            for (int i = 0; i < indicesRuta.Length; i++)
            {
                recorrido[i] = nombresVertices[indicesRuta[i]];
            }

            return new ResultadoRuta(
                true,
                tabla[indiceDestino, 1],
                recorrido
            );
        }

        private int ObtenerIndice(string lugar)
        {
            if (string.IsNullOrWhiteSpace(lugar))
                return -1;

            string nombre = lugar.Trim().ToUpperInvariant();

            return nombre switch
            {
                "LIB" or "LIBERIA" => 0,
                "CAÑAS" or "CANAS" => 1,
                "ALA" or "ALAJUELA" => 2,
                "OROTINA" => 3,
                "PUNTARENAS" => 4,
                "HEREDIA" => 5,
                "SJO" or "SAN JOSÉ" or "SAN JOSE" => 6,
                "CARTAGO" => 7,
                "GUÁPILES" or "GUAPILES" => 8,
                "TURRIALBA" => 9,
                "PARAÍSO" or "PARAISO" => 10,
                "SIQUIRRES" => 11,
                "LIM" or "LIMÓN" or "LIMON" => 12,
                _ => -1
            };
        }
    }
}
