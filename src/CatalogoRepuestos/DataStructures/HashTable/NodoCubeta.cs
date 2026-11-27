using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.DataStructures
{
    public class NodoCubeta
    {
        public string Clave;
        public Repuesto Valor;
        public NodoCubeta Siguiente;

        public NodoCubeta(string clave, Repuesto valor)
        {
            Clave = clave;
            Valor = valor;
        }
    }
}
