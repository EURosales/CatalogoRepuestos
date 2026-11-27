using CatalogoRepuestos.DataStructures;
using CatalogoRepuestos.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CatalogoRepuestos.Tests
{
    [TestClass]
    public class ArbolABBTests
    {
        private static Repuesto R(string cat, string nombre, string num = null) =>
            new Repuesto { NumeroParte = num ?? (cat + nombre), Categoria = cat, Nombre = nombre, Fabricante = "F" };

        private static ArbolABBRepuestos Crear(params Repuesto[] items)
        {
            var a = new ArbolABBRepuestos();
            foreach (var r in items) a.Insertar(r);
            return a;
        }

        private static List<string> Nombres(ArbolABBRepuestos a) => a.InOrden().Select(r => r.Nombre).ToList();

        [TestMethod]
        public void Arbol_vacio_InOrden_es_vacio()
        {
            var a = new ArbolABBRepuestos();
            Assert.AreEqual(0, a.InOrden().Count);
            Assert.AreEqual(0, a.Altura);
            Assert.IsFalse(a.Eliminar(R("A", "B")));
        }

        [TestMethod]
        public void InOrden_ordena_por_categoria_y_luego_nombre()
        {
            var a = Crear(R("Motor", "Pistón"), R("Filtros", "Aire"), R("Motor", "Biela"), R("Filtros", "Aceite"), R("Eléctrico", "Alternador"));
            CollectionAssert.AreEqual(new[] { "Alternador", "Aceite", "Aire", "Biela", "Pistón" }, Nombres(a));
        }

        [TestMethod]
        public void Mismo_categoria_y_nombre_con_distinto_numero_son_ambos_validos()
        {
            var a = Crear(R("C", "N", "P1"), R("C", "N", "P2"));
            Assert.AreEqual(2, a.Cantidad);
            Assert.IsFalse(a.Insertar(R("C", "N", "P1")));
        }

        [TestMethod]
        public void Eliminar_hoja()
        {
            var a = Crear(R("B", "n"), R("A", "n"), R("C", "n"));
            Assert.IsTrue(a.Eliminar("A", "n", "AN"));
            CollectionAssert.AreEqual(new[] { "n", "n" }, Nombres(a));
            Assert.AreEqual(2, a.Cantidad);
            Assert.IsNull(a.Buscar("A", "n", "AN"));
        }

        [TestMethod]
        public void Eliminar_nodo_con_un_hijo()
        {
            var a = Crear(R("B", "n"), R("A", "n"), R("C", "n"), R("D", "n"));
            Assert.IsTrue(a.Eliminar("C", "n", "CN"));
            Assert.AreEqual(3, a.Cantidad);
            Assert.IsNotNull(a.Buscar("D", "n", "DN"));
            CollectionAssert.AreEqual(new[] { "AN", "BN", "DN" }, a.InOrden().Select(r => r.NumeroParte).ToList());
        }

        [TestMethod]
        public void Eliminar_nodo_con_dos_hijos()
        {
            var a = Crear(R("D", "n"), R("B", "n"), R("F", "n"), R("A", "n"), R("C", "n"), R("E", "n"), R("G", "n"));
            Assert.IsTrue(a.Eliminar("B", "n", "BN"));
            CollectionAssert.AreEqual(new[] { "AN", "CN", "DN", "EN", "FN", "GN" }, a.InOrden().Select(r => r.NumeroParte).ToList());
        }

        [TestMethod]
        public void Eliminar_raiz_con_dos_hijos_y_hasta_vaciar()
        {
            var a = Crear(R("B", "n"), R("A", "n"), R("C", "n"));
            var raiz = a.Raiz.Valor;
            Assert.IsTrue(a.Eliminar(raiz));
            Assert.AreEqual(2, a.Cantidad);
            Assert.IsNull(a.Buscar(raiz.Categoria, raiz.Nombre, raiz.NumeroParte));
            foreach (var r in a.InOrden().ToList()) a.Eliminar(r);
            Assert.AreEqual(0, a.Cantidad);
            Assert.IsNull(a.Raiz);
        }

        [TestMethod]
        public void Eliminar_inexistente_devuelve_false()
        {
            var a = Crear(R("A", "n"));
            Assert.IsFalse(a.Eliminar("Z", "n", "ZN"));
            Assert.AreEqual(1, a.Cantidad);
        }

        [TestMethod]
        public void AVL_se_mantiene_equilibrado_con_inserciones_ordenadas()
        {
            var a = new ArbolABBRepuestos();
            for (int i = 0; i < 1023; i++) a.Insertar(R("C", "N" + i.ToString("D5")));
            Assert.AreEqual(10, a.Altura);
            Assert.AreEqual(1023, a.InOrden().Count);
        }

        [TestMethod]
        public void AVL_equilibrado_y_ordenado_tras_muchas_eliminaciones()
        {
            var a = new ArbolABBRepuestos();
            for (int i = 0; i < 500; i++) a.Insertar(R("C", "N" + i.ToString("D4")));
            for (int i = 0; i < 500; i += 2) a.Eliminar("C", "N" + i.ToString("D4"), "CN" + i.ToString("D4"));

            Assert.AreEqual(250, a.Cantidad);
            Assert.IsTrue(a.Altura <= 1.45 * Math.Log2(251) + 1);
            var nombres = Nombres(a);
            CollectionAssert.AreEqual(nombres.OrderBy(x => x, StringComparer.Ordinal).ToList(), nombres);
        }
    }
}
