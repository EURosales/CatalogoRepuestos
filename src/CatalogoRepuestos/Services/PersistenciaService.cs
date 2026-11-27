using System.Text.Encodings.Web;
using System.Text.Json;
using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.Services
{
    public class PersistenciaService
    {
        private static readonly JsonSerializerOptions Opciones = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public string RutaArchivo { get; }

        public PersistenciaService(string rutaArchivo)
        {
            RutaArchivo = rutaArchivo;
        }

        public static string RutaPorDefecto() =>
            Path.Combine(AppContext.BaseDirectory, "Data", "catalogo_inicial.json");

        public List<Repuesto> Cargar()
        {
            if (!File.Exists(RutaArchivo)) return new List<Repuesto>();
            string json = File.ReadAllText(RutaArchivo);
            if (string.IsNullOrWhiteSpace(json)) return new List<Repuesto>();
            return JsonSerializer.Deserialize<List<Repuesto>>(json, Opciones) ?? new List<Repuesto>();
        }

        public void Guardar(IEnumerable<Repuesto> repuestos)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(RutaArchivo));
            File.WriteAllText(RutaArchivo, JsonSerializer.Serialize(repuestos.ToList(), Opciones));
        }
    }
}
