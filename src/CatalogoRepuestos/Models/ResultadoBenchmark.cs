using System.Diagnostics;

namespace CatalogoRepuestos.Models
{
    public class ResultadoBenchmark
    {
        public int N { get; set; }
        public int Busquedas { get; set; }
        public long InsercionHashTicks { get; set; }
        public long InsercionAvlTicks { get; set; }
        public long BusquedaHashTicks { get; set; }
        public long BusquedaAvlTicks { get; set; }
        public long BusquedaSecuencialTicks { get; set; }
        public int AlturaArbol { get; set; }
        public EstadisticasHash Hash { get; set; }

        public static double AMs(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

        public double InsercionHashMs => AMs(InsercionHashTicks);
        public double InsercionAvlMs => AMs(InsercionAvlTicks);
        public double BusquedaHashMs => AMs(BusquedaHashTicks);
        public double BusquedaAvlMs => AMs(BusquedaAvlTicks);
        public double BusquedaSecuencialMs => AMs(BusquedaSecuencialTicks);
    }
}
