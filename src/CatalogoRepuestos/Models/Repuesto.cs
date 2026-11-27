namespace CatalogoRepuestos.Models
{
    public class Compatibilidad
    {
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public int AnioDesde { get; set; }
        public int AnioHasta { get; set; }

        public override string ToString() =>
            AnioDesde == AnioHasta
                ? $"{Marca} {Modelo} ({AnioDesde})"
                : $"{Marca} {Modelo} ({AnioDesde}-{AnioHasta})";
    }

    public class Repuesto
    {
        private string _numeroParte = "";
        private string _fabricante = "";
        private string _nombre = "";
        private string _categoria = "";
        private string _ubicacion = "";
        private string _especificaciones = "";

        /// <summary>Normaliza un número de parte: sin espacios externos y en mayúsculas.</summary>
        public static string NormalizarNumeroParte(string valor) =>
            (valor ?? "").Trim().ToUpperInvariant();

        public string NumeroParte
        {
            get => _numeroParte;
            set => _numeroParte = NormalizarNumeroParte(value);
        }

        public string Fabricante { get => _fabricante; set => _fabricante = (value ?? "").Trim(); }
        public string Nombre { get => _nombre; set => _nombre = (value ?? "").Trim(); }
        public string Categoria { get => _categoria; set => _categoria = (value ?? "").Trim(); }
        public string Especificaciones { get => _especificaciones; set => _especificaciones = (value ?? "").Trim(); }
        public string Ubicacion { get => _ubicacion; set => _ubicacion = (value ?? "").Trim(); }
        public int Stock { get; set; }
        public List<Compatibilidad> Compatibilidades { get; set; } = new List<Compatibilidad>();

        /// <summary>Copia los datos editables desde otro repuesto, conservando la identidad de este objeto.</summary>
        public void CopiarDatosDesde(Repuesto otro)
        {
            NumeroParte = otro.NumeroParte;
            Fabricante = otro.Fabricante;
            Nombre = otro.Nombre;
            Categoria = otro.Categoria;
            Especificaciones = otro.Especificaciones;
            Ubicacion = otro.Ubicacion;
            Stock = otro.Stock;
            Compatibilidades = otro.Compatibilidades
                .Select(c => new Compatibilidad { Marca = c.Marca, Modelo = c.Modelo, AnioDesde = c.AnioDesde, AnioHasta = c.AnioHasta })
                .ToList();
        }

        public override string ToString() => $"{NumeroParte} - {Nombre}";
    }
}
