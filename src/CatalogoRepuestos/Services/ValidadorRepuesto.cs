using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.Services
{
    public static class ValidadorRepuesto
    {
        public const int AnioMinimo = 1900;
        public const int AnioMaximo = 2100;

        /// <summary>Devuelve la lista de errores; vacía si el repuesto es válido.</summary>
        public static List<string> Validar(Repuesto r)
        {
            var errores = new List<string>();
            if (r == null)
            {
                errores.Add("El repuesto es nulo.");
                return errores;
            }

            if (string.IsNullOrWhiteSpace(r.NumeroParte)) errores.Add("El número de parte es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.Nombre)) errores.Add("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.Fabricante)) errores.Add("El fabricante es obligatorio.");
            if (string.IsNullOrWhiteSpace(r.Categoria)) errores.Add("La categoría es obligatoria.");
            if (r.Stock < 0) errores.Add("El stock no puede ser negativo.");

            foreach (var c in r.Compatibilidades ?? new List<Compatibilidad>())
            {
                if (string.IsNullOrWhiteSpace(c.Marca) || string.IsNullOrWhiteSpace(c.Modelo))
                    errores.Add("Cada compatibilidad requiere marca y modelo.");
                if (c.AnioDesde < AnioMinimo || c.AnioHasta > AnioMaximo || c.AnioDesde > c.AnioHasta)
                    errores.Add($"Rango de años inválido en {c.Marca} {c.Modelo} ({c.AnioDesde}-{c.AnioHasta}).");
            }
            return errores;
        }
    }
}
