using CatalogoRepuestos.Models;

namespace CatalogoRepuestos.UI
{
    /// <summary>Diálogo de registro/edición. El callback devuelve null si se guardó o el mensaje de error.</summary>
    public class FormularioRepuesto : Form
    {
        private readonly Func<Repuesto, string> _guardar;
        private readonly TextBox _txtNumero = new TextBox();
        private readonly TextBox _txtNombre = new TextBox();
        private readonly TextBox _txtFabricante = new TextBox();
        private readonly ComboBox _cmbCategoria = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown };
        private readonly TextBox _txtStock = new TextBox { Text = "0" };
        private readonly TextBox _txtUbicacion = new TextBox();
        private readonly TextBox _txtEspecificaciones = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical };
        private readonly TextBox _txtCompat = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true };

        public Repuesto Resultado { get; private set; }

        public FormularioRepuesto(Func<Repuesto, string> guardar, Repuesto existente)
        {
            _guardar = guardar;
            Text = existente == null ? "Nuevo repuesto" : "Editar repuesto";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 560);

            _cmbCategoria.Items.AddRange(new object[]
                { "Motor", "Filtros", "Eléctrico", "Enfriamiento", "Transmisión", "Lubricación", "Combustible", "Distribución", "Escape" });

            int y = 12;
            Agregar("N° de parte *", _txtNumero, ref y, 24);
            Agregar("Nombre *", _txtNombre, ref y, 24);
            Agregar("Fabricante *", _txtFabricante, ref y, 24);
            Agregar("Categoría *", _cmbCategoria, ref y, 24);
            Agregar("Stock", _txtStock, ref y, 24);
            Agregar("Ubicación", _txtUbicacion, ref y, 24);
            Agregar("Especificaciones", _txtEspecificaciones, ref y, 70);
            Agregar("Compatibilidad (una por línea: Marca;Modelo;AñoDesde-AñoHasta)", _txtCompat, ref y, 90);

            var ok = new Button { Text = "Guardar", Left = 290, Top = y + 4, Width = 85, Height = 30 };
            var cancelar = new Button { Text = "Cancelar", Left = 385, Top = y + 4, Width = 85, Height = 30, DialogResult = DialogResult.Cancel };
            ok.Click += (s, e) => Aceptar();
            Controls.Add(ok);
            Controls.Add(cancelar);
            CancelButton = cancelar;
            ClientSize = new Size(480, y + 48);

            if (existente != null)
            {
                _txtNumero.Text = existente.NumeroParte;
                _txtNombre.Text = existente.Nombre;
                _txtFabricante.Text = existente.Fabricante;
                _cmbCategoria.Text = existente.Categoria;
                _txtStock.Text = existente.Stock.ToString();
                _txtUbicacion.Text = existente.Ubicacion;
                _txtEspecificaciones.Text = existente.Especificaciones;
                _txtCompat.Text = string.Join("\r\n", existente.Compatibilidades.Select(c =>
                    $"{c.Marca};{c.Modelo};{c.AnioDesde}-{c.AnioHasta}"));
            }
        }

        private void Agregar(string etiqueta, Control control, ref int y, int alto)
        {
            Controls.Add(new Label { Text = etiqueta, Left = 12, Top = y, Width = 456, Height = 16 });
            control.Left = 12;
            control.Top = y + 18;
            control.Width = 456;
            control.Height = alto;
            Controls.Add(control);
            y += alto + 26;
        }

        private void Aceptar()
        {
            Repuesto r;
            try
            {
                if (!int.TryParse(_txtStock.Text.Trim(), out int stock))
                    throw new FormatException("El stock debe ser un número entero.");
                r = new Repuesto
                {
                    NumeroParte = _txtNumero.Text,
                    Nombre = _txtNombre.Text,
                    Fabricante = _txtFabricante.Text,
                    Categoria = _cmbCategoria.Text,
                    Stock = stock,
                    Ubicacion = _txtUbicacion.Text,
                    Especificaciones = _txtEspecificaciones.Text,
                    Compatibilidades = ParsearCompatibilidad(_txtCompat.Lines)
                };
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string error = _guardar(r);
            if (error != null)
            {
                MessageBox.Show(error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Resultado = r;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static List<Compatibilidad> ParsearCompatibilidad(string[] lineas)
        {
            var lista = new List<Compatibilidad>();
            foreach (var linea in lineas.Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                var partes = linea.Split(';');
                if (partes.Length != 3)
                    throw new FormatException($"Compatibilidad inválida: '{linea}'. Use Marca;Modelo;AñoDesde-AñoHasta.");
                var anios = partes[2].Split('-');
                if (!int.TryParse(anios[0].Trim(), out int desde) ||
                    !int.TryParse(anios[^1].Trim(), out int hasta) || anios.Length > 2)
                    throw new FormatException($"Rango de años inválido en: '{linea}'.");
                lista.Add(new Compatibilidad { Marca = partes[0].Trim(), Modelo = partes[1].Trim(), AnioDesde = desde, AnioHasta = hasta });
            }
            return lista;
        }
    }
}
