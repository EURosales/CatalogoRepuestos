using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.DataStructures
{
    public class NodoABB
    {
        public Repuesto Valor;
        public NodoABB Izquierdo;
        public NodoABB Derecho;
        public int Altura = 1;

        public NodoABB(Repuesto valor)
        {
            Valor = valor;
        }
    }
}
