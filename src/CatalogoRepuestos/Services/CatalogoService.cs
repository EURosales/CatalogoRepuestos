using CatalogoRepuestos.DataStructures;
using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.Services
{
    /// <summary>
    /// Fachada del catálogo. Mantiene sincronizados la tabla hash y el árbol AVL,
    /// que referencian siempre el mismo objeto Repuesto.
    /// Errores de validación: ArgumentException. Duplicados / inexistentes: InvalidOperationException.
    /// </summary>
    public class CatalogoService
    {
        private readonly TablaHashRepuestos _tabla;
        private readonly ArbolABBRepuestos _arbol = new ArbolABBRepuestos();

        public CatalogoService() : this(new TablaHashRepuestos())
        {
        }

        public CatalogoService(TablaHashRepuestos tabla)
        {
            _tabla = tabla ?? throw new ArgumentNullException(nameof(tabla));
        }

        public int Cantidad => _tabla.Cantidad;
        public TablaHashRepuestos Tabla => _tabla;
        public ArbolABBRepuestos Arbol => _arbol;

        public Repuesto Registrar(Repuesto repuesto)
        {
            var errores = ValidadorRepuesto.Validar(repuesto);
            if (errores.Count > 0) throw new ArgumentException(string.Join(Environment.NewLine, errores));
            if (_tabla.Contiene(repuesto.NumeroParte))
                throw new InvalidOperationException($"Ya existe un repuesto con el número de parte {repuesto.NumeroParte}.");

            _tabla.Insertar(repuesto);
            if (!_arbol.Insertar(repuesto))
            {
                _tabla.Eliminar(repuesto.NumeroParte);
                throw new InvalidOperationException("No se pudo insertar el repuesto en el árbol.");
            }
            return repuesto;
        }

        public Repuesto BuscarPorNumeroParte(string numeroParte) => _tabla.Buscar(numeroParte);

        /// <summary>Búsqueda secundaria por fabricante (coincidencia parcial, sin distinguir mayúsculas), ordenada.</summary>
        public List<Repuesto> BuscarPorFabricante(string fabricante)
        {
            if (string.IsNullOrWhiteSpace(fabricante)) return new List<Repuesto>();
            string f = fabricante.Trim();
            return _arbol.InOrden()
                .Where(r => r.Fabricante.Contains(f, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>Filtro libre por número de parte, nombre, categoría o fabricante.</summary>
        public List<Repuesto> Filtrar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return ListarOrdenado();
            string t = texto.Trim();
            return _arbol.InOrden().Where(r =>
                r.NumeroParte.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                r.Nombre.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                r.Categoria.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                r.Fabricante.Contains(t, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Repuesto> ListarOrdenado() => _arbol.InOrden();

        /// <summary>
        /// Modifica el repuesto identificado por numeroParteActual. Se quita de ambas estructuras con la clave
        /// anterior y se reinserta con la nueva, de modo que se reubica en el árbol y se reindexa en el hash.
        /// </summary>
        public Repuesto Editar(string numeroParteActual, Repuesto nuevosDatos)
        {
            var actual = _tabla.Buscar(numeroParteActual)
                ?? throw new InvalidOperationException($"No existe el repuesto {Repuesto.NormalizarNumeroParte(numeroParteActual)}.");

            var errores = ValidadorRepuesto.Validar(nuevosDatos);
            if (errores.Count > 0) throw new ArgumentException(string.Join(Environment.NewLine, errores));

            bool cambiaNumero = !string.Equals(actual.NumeroParte, nuevosDatos.NumeroParte, StringComparison.Ordinal);
            if (cambiaNumero && _tabla.Contiene(nuevosDatos.NumeroParte))
                throw new InvalidOperationException($"Ya existe un repuesto con el número de parte {nuevosDatos.NumeroParte}.");

            _arbol.Eliminar(actual);
            _tabla.Eliminar(actual.NumeroParte);
            actual.CopiarDatosDesde(nuevosDatos);
            _tabla.Insertar(actual);
            _arbol.Insertar(actual);
            return actual;
        }

        public bool Eliminar(string numeroParte)
        {
            var r = _tabla.Buscar(numeroParte);
            if (r == null) return false;
            _arbol.Eliminar(r);
            _tabla.Eliminar(r.NumeroParte);
            return true;
        }

        /// <summary>Carga un lote; devuelve la cantidad de registros rechazados (inválidos o duplicados).</summary>
        public int CargarLote(IEnumerable<Repuesto> repuestos)
        {
            int rechazados = 0;
            foreach (var r in repuestos)
            {
                try { Registrar(r); }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException) { rechazados++; }
            }
            return rechazados;
        }

        public void Vaciar()
        {
            _tabla.Limpiar();
            _arbol.Limpiar();
        }

        public EstadisticasHash ObtenerEstadisticasHash() => _tabla.ObtenerEstadisticas();
    }
}
