using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.DataStructures
{
    /// <summary>
    /// Árbol binario de búsqueda ordenado por (categoría, nombre) y autoequilibrado (AVL).
    /// Como dos repuestos pueden compartir categoría y nombre, el número de parte actúa como
    /// desempate para que la clave completa sea única.
    /// </summary>
    public class ArbolABBRepuestos
    {
        private NodoABB _raiz;

        public int Cantidad { get; private set; }
        public NodoABB Raiz => _raiz;
        public int Altura => Alt(_raiz);

        public static int CompararClaves(string cat1, string nom1, string num1, string cat2, string nom2, string num2)
        {
            int c = string.Compare(cat1, cat2, StringComparison.OrdinalIgnoreCase);
            if (c != 0) return c;
            c = string.Compare(nom1, nom2, StringComparison.OrdinalIgnoreCase);
            if (c != 0) return c;
            return string.CompareOrdinal(num1, num2);
        }

        public bool Insertar(Repuesto repuesto)
        {
            if (repuesto == null) throw new ArgumentNullException(nameof(repuesto));
            bool insertado = false;
            _raiz = Insertar(_raiz, repuesto, ref insertado);
            if (insertado) Cantidad++;
            return insertado;
        }

        public bool Eliminar(Repuesto repuesto) =>
            repuesto != null && Eliminar(repuesto.Categoria, repuesto.Nombre, repuesto.NumeroParte);

        public bool Eliminar(string categoria, string nombre, string numeroParte)
        {
            bool eliminado = false;
            _raiz = Eliminar(_raiz, categoria, nombre, numeroParte, ref eliminado);
            if (eliminado) Cantidad--;
            return eliminado;
        }

        public Repuesto Buscar(string categoria, string nombre, string numeroParte)
        {
            var n = _raiz;
            while (n != null)
            {
                var v = n.Valor;
                int c = CompararClaves(categoria, nombre, numeroParte, v.Categoria, v.Nombre, v.NumeroParte);
                if (c == 0) return v;
                n = c < 0 ? n.Izquierdo : n.Derecho;
            }
            return null;
        }

        /// <summary>Recorrido InOrden iterativo: izquierda, nodo, derecha.</summary>
        public List<Repuesto> InOrden()
        {
            var resultado = new List<Repuesto>(Cantidad);
            var pila = new Stack<NodoABB>();
            var actual = _raiz;
            while (actual != null || pila.Count > 0)
            {
                while (actual != null)
                {
                    pila.Push(actual);
                    actual = actual.Izquierdo;
                }
                actual = pila.Pop();
                resultado.Add(actual.Valor);
                actual = actual.Derecho;
            }
            return resultado;
        }

        public void Limpiar()
        {
            _raiz = null;
            Cantidad = 0;
        }

        private NodoABB Insertar(NodoABB nodo, Repuesto r, ref bool insertado)
        {
            if (nodo == null)
            {
                insertado = true;
                return new NodoABB(r);
            }
            var v = nodo.Valor;
            int c = CompararClaves(r.Categoria, r.Nombre, r.NumeroParte, v.Categoria, v.Nombre, v.NumeroParte);
            if (c < 0) nodo.Izquierdo = Insertar(nodo.Izquierdo, r, ref insertado);
            else if (c > 0) nodo.Derecho = Insertar(nodo.Derecho, r, ref insertado);
            else return nodo;
            return Balancear(nodo);
        }

        private NodoABB Eliminar(NodoABB nodo, string cat, string nom, string num, ref bool eliminado)
        {
            if (nodo == null) return null;
            var v = nodo.Valor;
            int c = CompararClaves(cat, nom, num, v.Categoria, v.Nombre, v.NumeroParte);
            if (c < 0) nodo.Izquierdo = Eliminar(nodo.Izquierdo, cat, nom, num, ref eliminado);
            else if (c > 0) nodo.Derecho = Eliminar(nodo.Derecho, cat, nom, num, ref eliminado);
            else
            {
                eliminado = true;
                if (nodo.Izquierdo == null) return nodo.Derecho;   // hoja o un hijo
                if (nodo.Derecho == null) return nodo.Izquierdo;   // un hijo

                // Dos hijos: se reemplaza por el sucesor inOrden
                var sucesor = nodo.Derecho;
                while (sucesor.Izquierdo != null) sucesor = sucesor.Izquierdo;
                nodo.Valor = sucesor.Valor;
                bool dummy = false;
                nodo.Derecho = Eliminar(nodo.Derecho, sucesor.Valor.Categoria, sucesor.Valor.Nombre, sucesor.Valor.NumeroParte, ref dummy);
            }
            return Balancear(nodo);
        }

        private static int Alt(NodoABB n) => n?.Altura ?? 0;
        private static void Actualizar(NodoABB n) => n.Altura = 1 + Math.Max(Alt(n.Izquierdo), Alt(n.Derecho));
        private static int Factor(NodoABB n) => Alt(n.Izquierdo) - Alt(n.Derecho);

        private static NodoABB RotarDerecha(NodoABB y)
        {
            var x = y.Izquierdo;
            y.Izquierdo = x.Derecho;
            x.Derecho = y;
            Actualizar(y);
            Actualizar(x);
            return x;
        }

        private static NodoABB RotarIzquierda(NodoABB x)
        {
            var y = x.Derecho;
            x.Derecho = y.Izquierdo;
            y.Izquierdo = x;
            Actualizar(x);
            Actualizar(y);
            return y;
        }

        private static NodoABB Balancear(NodoABB n)
        {
            Actualizar(n);
            int f = Factor(n);
            if (f > 1)
            {
                if (Factor(n.Izquierdo) < 0) n.Izquierdo = RotarIzquierda(n.Izquierdo);
                return RotarDerecha(n);
            }
            if (f < -1)
            {
                if (Factor(n.Derecho) > 0) n.Derecho = RotarDerecha(n.Derecho);
                return RotarIzquierda(n);
            }
            return n;
        }
    }
}
