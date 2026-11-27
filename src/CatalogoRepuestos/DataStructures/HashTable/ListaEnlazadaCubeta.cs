namespace CatalogoRepuestos.DataStructures
{
    /// <summary>Lista enlazada simple manual que resuelve las colisiones de una cubeta.</summary>
    public class ListaEnlazadaCubeta
    {
        public NodoCubeta Cabeza { get; private set; }
        public int Cantidad { get; private set; }

        public NodoCubeta Buscar(string clave)
        {
            for (var n = Cabeza; n != null; n = n.Siguiente)
                if (string.Equals(n.Clave, clave, StringComparison.Ordinal)) return n;
            return null;
        }

        public void AgregarAlFinal(NodoCubeta nodo)
        {
            nodo.Siguiente = null;
            if (Cabeza == null) Cabeza = nodo;
            else
            {
                var ultimo = Cabeza;
                while (ultimo.Siguiente != null) ultimo = ultimo.Siguiente;
                ultimo.Siguiente = nodo;
            }
            Cantidad++;
        }

        public bool Eliminar(string clave)
        {
            NodoCubeta anterior = null;
            for (var n = Cabeza; n != null; anterior = n, n = n.Siguiente)
            {
                if (!string.Equals(n.Clave, clave, StringComparison.Ordinal)) continue;
                if (anterior == null) Cabeza = n.Siguiente;
                else anterior.Siguiente = n.Siguiente;
                n.Siguiente = null;
                Cantidad--;
                return true;
            }
            return false;
        }

        /// <summary>Entrega la cadena completa de nodos y deja la lista vacía (usado en el rehashing).</summary>
        public NodoCubeta VaciarYObtenerCabeza()
        {
            var cabeza = Cabeza;
            Cabeza = null;
            Cantidad = 0;
            return cabeza;
        }
    }
}
