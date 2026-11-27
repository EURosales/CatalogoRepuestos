using CatalogoRepuestos.Models;
using CatalogoRepuestos.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CatalogoRepuestos.Tests
{
    [TestClass]
    public class CatalogoServiceTests
    {
        private static Repuesto R(string num, string nombre = "Bujía", string cat = "Motor", string fab = "Bosch", int stock = 5) =>
            new Repuesto { NumeroParte = num, Nombre = nombre, Categoria = cat, Fabricante = fab, Stock = stock };

        [TestMethod]
        public void Catalogo_vacio_lista_busca_y_elimina_sin_errores()
        {
            var s = new CatalogoService();
            Assert.AreEqual(0, s.ListarOrdenado().Count);
            Assert.IsNull(s.BuscarPorNumeroParte("X"));
            Assert.IsNull(s.BuscarPorNumeroParte(""));
            Assert.IsFalse(s.Eliminar("X"));
            Assert.AreEqual(0, s.Filtrar("a").Count);
        }

        [DataTestMethod]
        [DataRow("", "n", "c", "f")]
        [DataRow("p", "", "c", "f")]
        [DataRow("p", "n", " ", "f")]
        [DataRow("p", "n", "c", "")]
        public void Registrar_exige_campos_obligatorios(string num, string nombre, string cat, string fab)
        {
            var s = new CatalogoService();
            Assert.ThrowsException<ArgumentException>(() => s.Registrar(R(num, nombre, cat, fab)));
            Assert.AreEqual(0, s.Cantidad);
        }

        [TestMethod]
        public void Registrar_rechaza_stock_negativo()
        {
            var s = new CatalogoService();
            Assert.ThrowsException<ArgumentException>(() => s.Registrar(R("A1", stock: -1)));
        }

        [TestMethod]
        public void Registrar_rechaza_rango_de_anios_invalido()
        {
            var s = new CatalogoService();
            var r = R("A1");
            r.Compatibilidades.Add(new Compatibilidad { Marca = "Ford", Modelo = "Focus", AnioDesde = 2020, AnioHasta = 2010 });
            Assert.ThrowsException<ArgumentException>(() => s.Registrar(r));
        }

        [TestMethod]
        public void Registrar_bloquea_duplicados_aunque_cambien_espacios_o_mayusculas()
        {
            var s = new CatalogoService();
            s.Registrar(R("ab-1"));
            Assert.ThrowsException<InvalidOperationException>(() => s.Registrar(R("  AB-1 ")));
            Assert.AreEqual(1, s.Cantidad);
            Assert.AreEqual(1, s.ListarOrdenado().Count);
        }

        [TestMethod]
        public void Hash_y_arbol_referencian_el_mismo_objeto()
        {
            var s = new CatalogoService();
            var r = s.Registrar(R("ab-1"));
            Assert.AreSame(r, s.BuscarPorNumeroParte(" AB-1"));
            Assert.AreSame(r, s.ListarOrdenado().Single());
        }

        [TestMethod]
        public void Listado_ordenado_por_categoria_y_nombre()
        {
            var s = new CatalogoService();
            s.Registrar(R("1", "Pistón", "Motor"));
            s.Registrar(R("2", "Aire", "Filtros"));
            s.Registrar(R("3", "Biela", "Motor"));
            CollectionAssert.AreEqual(new[] { "2", "3", "1" }, s.ListarOrdenado().Select(r => r.NumeroParte).ToList());
        }

        [TestMethod]
        public void Editar_categoria_reubica_el_nodo_en_el_arbol()
        {
            var s = new CatalogoService();
            s.Registrar(R("1", "Aire", "Filtros"));
            s.Registrar(R("2", "Biela", "Motor"));
            var nuevo = R("1", "Aire", "Zeta");
            s.Editar("1", nuevo);
            CollectionAssert.AreEqual(new[] { "2", "1" }, s.ListarOrdenado().Select(r => r.NumeroParte).ToList());
            Assert.IsNull(s.Arbol.Buscar("Filtros", "Aire", "1"));
            Assert.AreEqual(2, s.Arbol.Cantidad);
        }

        [TestMethod]
        public void Editar_numero_de_parte_reindexa_el_hash()
        {
            var s = new CatalogoService();
            var original = s.Registrar(R("old-1"));
            var editado = s.Editar("OLD-1", R("new-9"));
            Assert.AreSame(original, editado);
            Assert.IsNull(s.BuscarPorNumeroParte("OLD-1"));
            Assert.AreSame(original, s.BuscarPorNumeroParte("NEW-9"));
            Assert.AreEqual(1, s.Cantidad);
            Assert.AreEqual(1, s.Arbol.Cantidad);
        }

        [TestMethod]
        public void Editar_a_un_numero_existente_falla_sin_alterar_nada()
        {
            var s = new CatalogoService();
            s.Registrar(R("1", "A"));
            s.Registrar(R("2", "B"));
            Assert.ThrowsException<InvalidOperationException>(() => s.Editar("1", R("2", "A")));
            Assert.IsNotNull(s.BuscarPorNumeroParte("1"));
            Assert.AreEqual(2, s.ListarOrdenado().Count);
        }

        [TestMethod]
        public void Editar_con_datos_invalidos_o_inexistente_falla()
        {
            var s = new CatalogoService();
            s.Registrar(R("1"));
            Assert.ThrowsException<ArgumentException>(() => s.Editar("1", R("1", stock: -3)));
            Assert.ThrowsException<InvalidOperationException>(() => s.Editar("99", R("99")));
            Assert.AreEqual(5, s.BuscarPorNumeroParte("1").Stock);
        }

        [TestMethod]
        public void Eliminar_quita_de_hash_y_arbol()
        {
            var s = new CatalogoService();
            s.Registrar(R("1"));
            Assert.IsTrue(s.Eliminar(" 1 "));
            Assert.AreEqual(0, s.Cantidad);
            Assert.AreEqual(0, s.Arbol.Cantidad);
            Assert.IsNull(s.BuscarPorNumeroParte("1"));
        }

        [TestMethod]
        public void Busqueda_secundaria_por_fabricante()
        {
            var s = new CatalogoService();
            s.Registrar(R("1", fab: "Bosch"));
            s.Registrar(R("2", "Otro", fab: "Denso"));
            Assert.AreEqual(1, s.BuscarPorFabricante(" bosch ").Count);
            Assert.AreEqual(0, s.BuscarPorFabricante("").Count);
        }

        [TestMethod]
        public void CargarLote_cuenta_rechazados()
        {
            var s = new CatalogoService();
            int rechazados = s.CargarLote(new[] { R("1"), R("1"), R("", "x"), R("2", "Otra") });
            Assert.AreEqual(2, rechazados);
            Assert.AreEqual(2, s.Cantidad);
        }

        [TestMethod]
        public void Catalogo_con_colisiones_forzadas_se_mantiene_consistente()
        {
            var s = new CatalogoService(new DataStructures.TablaHashRepuestos(8, 0.75, _ => 1));
            for (int i = 0; i < 20; i++) s.Registrar(R("P" + i, "N" + i));
            s.Eliminar("P10");
            Assert.AreEqual(19, s.ListarOrdenado().Count);
            Assert.IsNull(s.BuscarPorNumeroParte("P10"));
            Assert.IsNotNull(s.BuscarPorNumeroParte("P19"));
        }

        [TestMethod]
        public void Benchmark_pequenio_encuentra_todos_los_elementos()
        {
            var r = new BenchmarkService().Ejecutar(500, 100);
            Assert.AreEqual(500, r.N);
            Assert.IsTrue(r.AlturaArbol <= 14);
        }
    }
}
