using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.DataStructures
{
    /// <summary>
    /// Tabla hash con encadenamiento separado, implementada manualmente.
    /// La clave es el número de parte normalizado. Rehashing automático cuando n/m supera el umbral.
    /// </summary>
    public class TablaHashRepuestos
    {
        private ListaEnlazadaCubeta[] _cubetas;
        private readonly Func<string, int> _funcionHash;
        private long _colisionesAcumuladas;
        private int _rehashes;

        public double UmbralFactorCarga { get; }
        public int Cantidad { get; private set; }
        public int Capacidad => _cubetas.Length;
        public double FactorCarga => (double)Cantidad / _cubetas.Length;

        /// <param name="funcionHash">Opcional: permite forzar colisiones en pruebas. Por defecto usa la función hash propia.</param>
        public TablaHashRepuestos(int capacidadInicial = 16, double umbral = 0.75, Func<string, int> funcionHash = null)
        {
            if (capacidadInicial < 1) throw new ArgumentOutOfRangeException(nameof(capacidadInicial));
            if (umbral <= 0) throw new ArgumentOutOfRangeException(nameof(umbral));
            UmbralFactorCarga = umbral;
            _funcionHash = funcionHash ?? FuncionHashPropia;
            _cubetas = CrearCubetas(capacidadInicial);
        }

        /// <summary>FNV-1a de 32 bits sobre los caracteres de la clave.</summary>
        public static int FuncionHashPropia(string clave)
        {
            unchecked
            {
                uint h = 2166136261;
                foreach (char c in clave)
                {
                    h ^= c;
                    h *= 16777619;
                }
                return (int)(h & 0x7FFFFFFF);
            }
        }

        private static ListaEnlazadaCubeta[] CrearCubetas(int n)
        {
            var arr = new ListaEnlazadaCubeta[n];
            for (int i = 0; i < n; i++) arr[i] = new ListaEnlazadaCubeta();
            return arr;
        }

        private int Indice(string clave, int capacidad) => (_funcionHash(clave) & 0x7FFFFFFF) % capacidad;

        public bool Insertar(Repuesto repuesto)
        {
            if (repuesto == null) throw new ArgumentNullException(nameof(repuesto));
            string clave = Repuesto.NormalizarNumeroParte(repuesto.NumeroParte);
            if (clave.Length == 0) throw new ArgumentException("El número de parte es obligatorio.");

            var lista = _cubetas[Indice(clave, _cubetas.Length)];
            if (lista.Buscar(clave) != null) return false;

            if (lista.Cantidad > 0) _colisionesAcumuladas++;
            lista.AgregarAlFinal(new NodoCubeta(clave, repuesto));
            Cantidad++;

            if (FactorCarga > UmbralFactorCarga) Rehash();
            return true;
        }

        public Repuesto Buscar(string numeroParte)
        {
            string clave = Repuesto.NormalizarNumeroParte(numeroParte);
            if (clave.Length == 0) return null;
            return _cubetas[Indice(clave, _cubetas.Length)].Buscar(clave)?.Valor;
        }

        public bool Contiene(string numeroParte) => Buscar(numeroParte) != null;

        public bool Eliminar(string numeroParte)
        {
            string clave = Repuesto.NormalizarNumeroParte(numeroParte);
            if (clave.Length == 0) return false;
            bool ok = _cubetas[Indice(clave, _cubetas.Length)].Eliminar(clave);
            if (ok) Cantidad--;
            return ok;
        }

        public void Limpiar()
        {
            _cubetas = CrearCubetas(16);
            Cantidad = 0;
            _colisionesAcumuladas = 0;
            _rehashes = 0;
        }

        private void Rehash()
        {
            int nuevaCapacidad = _cubetas.Length * 2 + 1;
            var nuevas = CrearCubetas(nuevaCapacidad);
            foreach (var lista in _cubetas)
            {
                var nodo = lista.VaciarYObtenerCabeza();
                while (nodo != null)
                {
                    var siguiente = nodo.Siguiente;
                    nuevas[Indice(nodo.Clave, nuevaCapacidad)].AgregarAlFinal(nodo);
                    nodo = siguiente;
                }
            }
            _cubetas = nuevas;
            _rehashes++;
        }

        public IEnumerable<Repuesto> Elementos()
        {
            foreach (var lista in _cubetas)
                for (var n = lista.Cabeza; n != null; n = n.Siguiente)
                    yield return n.Valor;
        }

        public EstadisticasHash ObtenerEstadisticas()
        {
            int ocupadas = 0, actuales = 0, maxCadena = 0;
            foreach (var lista in _cubetas)
            {
                if (lista.Cantidad == 0) continue;
                ocupadas++;
                actuales += lista.Cantidad - 1;
                if (lista.Cantidad > maxCadena) maxCadena = lista.Cantidad;
            }
            return new EstadisticasHash
            {
                Capacidad = _cubetas.Length,
                Elementos = Cantidad,
                FactorCarga = FactorCarga,
                UmbralRehash = UmbralFactorCarga,
                CubetasOcupadas = ocupadas,
                ColisionesActuales = actuales,
                ColisionesAcumuladas = _colisionesAcumuladas,
                LongitudMaximaCadena = maxCadena,
                Rehashes = _rehashes
            };
        }
    }
}
