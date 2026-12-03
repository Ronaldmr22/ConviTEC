using Grafo;
using System;
public class PlanificadorRutasTemporal : IPlanificadorRutas
{
    private static readonly string[] ComponenteGuanacaste = { "LIB", "Liberia", "Cañas" };

    private static readonly string[] ComponenteCentral =
    {
        "ALA", "SJO", "LIM",
        "Alajuela", "San José", "Limón", "Puntarenas", "Orotina", "Heredia",
        "Cartago", "Paraíso", "Turrialba", "Guápiles", "Siquirres"
    };

    public bool ExisteRuta(string origen, string destino)
    {
        int componenteOrigen = Componente(origen);
        int componenteDestino = Componente(destino);
        return componenteOrigen != 0 && componenteOrigen == componenteDestino;
    }

    public ResultadoRuta CalcularRuta(string origen, string destino)
    {
        // Implementación provisional.
        // El planificador definitivo utilizará Dijkstra.

        bool alcanzable = ExisteRuta(origen, destino);

        return new ResultadoRuta(
            alcanzable,
            -1,
            new string[0]
        );
    }


    // 1 = Guanacaste, 2 = central, 0 = desconocido
    private static int Componente(string lugar)
    {
        if (Contiene(ComponenteGuanacaste, lugar)) { return 1; }
        if (Contiene(ComponenteCentral, lugar)) { return 2; }
        return 0;
    }

    private static bool Contiene(string[] lugares, string lugar)
    {
        for (int i = 0; i < lugares.Length; i++)
        {
            if (string.Equals(lugares[i], lugar?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}
