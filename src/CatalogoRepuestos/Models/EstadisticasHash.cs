namespace CatalogoRepuestos.Models
{
    public class EstadisticasHash
    {
        public int Capacidad { get; set; }
        public int Elementos { get; set; }
        public double FactorCarga { get; set; }
        public double UmbralRehash { get; set; }
        public int CubetasOcupadas { get; set; }
        public int ColisionesActuales { get; set; }
        public long ColisionesAcumuladas { get; set; }
        public int LongitudMaximaCadena { get; set; }
        public int Rehashes { get; set; }

        public override string ToString() =>
            $"Capacidad (m): {Capacidad}\r\n" +
            $"Elementos (n): {Elementos}\r\n" +
            $"Factor de carga (n/m): {FactorCarga:F3} (umbral {UmbralRehash:F2})\r\n" +
            $"Cubetas ocupadas: {CubetasOcupadas}\r\n" +
            $"Colisiones actuales: {ColisionesActuales}\r\n" +
            $"Colisiones acumuladas: {ColisionesAcumuladas}\r\n" +
            $"Cadena más larga: {LongitudMaximaCadena}\r\n" +
            $"Rehashes realizados: {Rehashes}";
    }
}
