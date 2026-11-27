using System.Diagnostics;
using CatalogoRepuestos.DataStructures;
using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.Services
{
    /// <summary>Compara búsqueda por Tabla Hash (O(1)), árbol AVL (O(log n)) y secuencial (O(n)).</summary>
    public class BenchmarkService
    {
        private static readonly string[] Categorias =
            { "Motor", "Filtros", "Eléctrico", "Enfriamiento", "Transmisión", "Lubricación", "Combustible", "Distribución", "Escape" };
        private static readonly string[] Fabricantes = { "Bosch", "Denso", "NGK", "Gates", "Mahle", "Valeo", "Monroe", "ACDelco" };

        public ResultadoBenchmark Ejecutar(int n, int busquedas = 2000, int semilla = 42)
        {
            if (n < 1) throw new ArgumentOutOfRangeException(nameof(n));
            var datos = GenerarDatos(n);
            var rnd = new Random(semilla);
            var objetivos = new Repuesto[busquedas];
            for (int i = 0; i < busquedas; i++) objetivos[i] = datos[rnd.Next(n)];

            var tabla = new TablaHashRepuestos();
            var arbol = new ArbolABBRepuestos();
            var resultado = new ResultadoBenchmark { N = n, Busquedas = busquedas };

            var sw = Stopwatch.StartNew();
            foreach (var r in datos) tabla.Insertar(r);
            resultado.InsercionHashTicks = sw.ElapsedTicks;

            sw.Restart();
            foreach (var r in datos) arbol.Insertar(r);
            resultado.InsercionAvlTicks = sw.ElapsedTicks;

            int aciertos = 0;
            sw.Restart();
            foreach (var o in objetivos) if (tabla.Buscar(o.NumeroParte) != null) aciertos++;
            resultado.BusquedaHashTicks = sw.ElapsedTicks;

            sw.Restart();
            foreach (var o in objetivos) if (arbol.Buscar(o.Categoria, o.Nombre, o.NumeroParte) != null) aciertos++;
            resultado.BusquedaAvlTicks = sw.ElapsedTicks;

            sw.Restart();
            foreach (var o in objetivos)
            {
                foreach (var r in datos)
                {
                    if (string.Equals(r.NumeroParte, o.NumeroParte, StringComparison.Ordinal)) { aciertos++; break; }
                }
            }
            resultado.BusquedaSecuencialTicks = sw.ElapsedTicks;

            if (aciertos != busquedas * 3) throw new InvalidOperationException("El benchmark no encontró todos los elementos esperados.");

            resultado.AlturaArbol = arbol.Altura;
            resultado.Hash = tabla.ObtenerEstadisticas();
            return resultado;
        }

        public static List<Repuesto> GenerarDatos(int n)
        {
            var lista = new List<Repuesto>(n);
            for (int i = 0; i < n; i++)
            {
                lista.Add(new Repuesto
                {
                    NumeroParte = $"PN-{i:D7}",
                    Fabricante = Fabricantes[i % Fabricantes.Length],
                    Nombre = $"Pieza {i % 977}",
                    Categoria = Categorias[i % Categorias.Length],
                    Stock = i % 50,
                    Ubicacion = $"A{i % 20}-{i % 10}"
                });
            }
            return lista;
        }
    }
}
