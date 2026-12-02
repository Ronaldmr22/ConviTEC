using System.Text.Json;
using Backend.Mensajes;
using Backend.Models;

namespace Backend.Servicios;
public class GestorReposiciones
{
    private readonly InventarioService inventario;
    private readonly GestorReservasLocales gestorReservas;
    private readonly string rutaArchivo;
    private readonly object candado = new object();
    private string[] reposicionesRealizadas;

    public GestorReposiciones(InventarioService inventario, GestorReservasLocales gestorReservas, ConfiguracionSede sede, IWebHostEnvironment entorno)
    {
        this.inventario = inventario;
        this.gestorReservas = gestorReservas;

        rutaArchivo = Path.Combine(
            entorno.ContentRootPath,
            sede.GetRutaDatos(),
            "reposiciones.json");

        reposicionesRealizadas = Cargar();
    }

    public bool Reponer(ReponerPedido mensaje)
    {
        return gestorReservas.ReponerReservaConfirmada(mensaje);
    }

    private string[] Cargar()
    {
        if (!File.Exists(rutaArchivo))
        {
            return Array.Empty<string>();
        }

        return JsonSerializer.Deserialize<string[]>(
            File.ReadAllText(rutaArchivo))
            ?? Array.Empty<string>();
    }

    private void Guardar(string[] registros)
    {
        string? carpeta = Path.GetDirectoryName(rutaArchivo);

        if (!string.IsNullOrEmpty(carpeta))
        {
            Directory.CreateDirectory(carpeta);
        }

        string temporal = rutaArchivo + ".tmp";

        File.WriteAllText(
            temporal,
            JsonSerializer.Serialize(
                registros,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));

        File.Move(temporal, rutaArchivo, true);
    }
}