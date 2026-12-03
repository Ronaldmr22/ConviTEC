using System;
using System.IO;
using System.Text.Json;
using Backend.Models;

namespace Backend.Persistencia
{
    public class RecorridosJson
    {
        private readonly string rutaArchivo;

        public RecorridosJson(string rutaDatos)
        {
            Directory.CreateDirectory(rutaDatos);
            rutaArchivo = Path.Combine(rutaDatos, "recorridos.json");
        }

        public RegistroRecorrido[] Cargar()
        {
            if (!File.Exists(rutaArchivo))
                return Array.Empty<RegistroRecorrido>();

            string contenido = File.ReadAllText(rutaArchivo);

            if (string.IsNullOrWhiteSpace(contenido))
                return Array.Empty<RegistroRecorrido>();

            return JsonSerializer.Deserialize<RegistroRecorrido[]>(contenido)
                   ?? Array.Empty<RegistroRecorrido>();
        }

        public void Guardar(RegistroRecorrido recorrido)
        {
            RegistroRecorrido[] anteriores = Cargar();

            RegistroRecorrido[] actualizados =
                new RegistroRecorrido[anteriores.Length + 1];

            Array.Copy(anteriores, actualizados, anteriores.Length);

            actualizados[anteriores.Length] = recorrido;

            string json = JsonSerializer.Serialize(
                actualizados,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(rutaArchivo, json);
        }
    }
}