using CatalogoRepuestos.DataStructures;
using CatalogoRepuestos.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CatalogoRepuestos.Tests
{
    [TestClass]
    public class TablaHashTests
    {
        private static Repuesto R(string numero) =>
            new Repuesto { NumeroParte = numero, Nombre = "N" + numero, Fabricante = "F", Categoria = "C" };

        [TestMethod]
        public void Insertar_y_Buscar_devuelve_el_mismo_objeto()
        {
            var t = new TablaHashRepuestos();
            var r = R("AB-1");
            Assert.IsTrue(t.Insertar(r));
            Assert.AreSame(r, t.Buscar("AB-1"));
            Assert.AreEqual(1, t.Cantidad);
        }

        [TestMethod]
        public void Busqueda_normaliza_espacios_y_minusculas()
        {
            var t = new TablaHashRepuestos();
            var r = R("  ab-1 ");
            t.Insertar(r);
            Assert.AreEqual("AB-1", r.NumeroParte);
            Assert.AreSame(r, t.Buscar(" ab-1  "));
        }

        [TestMethod]
        public void Duplicado_es_rechazado()
        {
            var t = new TablaHashRepuestos();
            Assert.IsTrue(t.Insertar(R("X1")));
            Assert.IsFalse(t.Insertar(R("x1")));
            Assert.AreEqual(1, t.Cantidad);
        }

        [TestMethod]
        public void Busqueda_vacia_o_inexistente_devuelve_null()
        {
            var t = new TablaHashRepuestos();
            Assert.IsNull(t.Buscar(""));
            Assert.IsNull(t.Buscar(null));
            Assert.IsNull(t.Buscar("NOEXISTE"));
            Assert.IsFalse(t.Eliminar("NOEXISTE"));
        }

        [TestMethod]
        public void Colisiones_forzadas_se_resuelven_con_encadenamiento()
        {
            var t = new TablaHashRepuestos(1000, 0.75, _ => 5);
            for (int i = 0; i < 10; i++) t.Insertar(R("P" + i));
            for (int i = 0; i < 10; i++) Assert.IsNotNull(t.Buscar("P" + i));

            var e = t.ObtenerEstadisticas();
            Assert.AreEqual(1, e.CubetasOcupadas);
            Assert.AreEqual(9, e.ColisionesActuales);
            Assert.AreEqual(9, e.ColisionesAcumuladas);
            Assert.AreEqual(10, e.LongitudMaximaCadena);
        }

        [TestMethod]
        public void Eliminar_en_cabeza_medio_y_cola_de_cadena()
        {
            var t = new TablaHashRepuestos(1000, 0.75, _ => 0);
            foreach (var n in new[] { "A", "B", "C", "D" }) t.Insertar(R(n));

            Assert.IsTrue(t.Eliminar("A"));
            Assert.IsTrue(t.Eliminar("C"));
            Assert.IsTrue(t.Eliminar("D"));
            Assert.IsNull(t.Buscar("A"));
            Assert.IsNull(t.Buscar("C"));
            Assert.IsNotNull(t.Buscar("B"));
            Assert.AreEqual(1, t.Cantidad);
        }

        [TestMethod]
        public void Rehashing_automatico_al_superar_el_umbral()
        {
            var t = new TablaHashRepuestos(4, 0.75);
            for (int i = 0; i < 100; i++) t.Insertar(R("K" + i));

            var e = t.ObtenerEstadisticas();
            Assert.IsTrue(e.Rehashes > 0);
            Assert.IsTrue(e.Capacidad > 4);
            Assert.IsTrue(t.FactorCarga <= 0.75);
            for (int i = 0; i < 100; i++) Assert.IsNotNull(t.Buscar("K" + i));
            Assert.AreEqual(100, t.Elementos().Count());
        }

        [TestMethod]
        public void Estadisticas_de_tabla_vacia()
        {
            var e = new TablaHashRepuestos().ObtenerEstadisticas();
            Assert.AreEqual(0, e.Elementos);
            Assert.AreEqual(0.0, e.FactorCarga);
            Assert.AreEqual(0, e.CubetasOcupadas);
        }

        [TestMethod]
        public void Funcion_hash_es_determinista_y_no_negativa()
        {
            Assert.AreEqual(TablaHashRepuestos.FuncionHashPropia("ABC"), TablaHashRepuestos.FuncionHashPropia("ABC"));
            Assert.IsTrue(TablaHashRepuestos.FuncionHashPropia("cualquier-clave-larga") >= 0);
        }

        [TestMethod]
        public void Insertar_sin_numero_de_parte_lanza_excepcion()
        {
            var t = new TablaHashRepuestos();
            Assert.ThrowsException<ArgumentException>(() => t.Insertar(R("   ")));
        }
    }
}
