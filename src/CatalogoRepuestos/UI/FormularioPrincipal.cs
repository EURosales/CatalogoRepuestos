using System.Globalization;
using System.Text;
using CatalogoRepuestos.Models;
using CatalogoRepuestos.Services;

namespace CatalogoRepuestos.UI
{
    public class FormularioPrincipal : Form
    {
        // Zonas del diagrama (coordenadas de la imagen 640x420) asociadas a cada categoría.
        private static readonly Dictionary<string, Rectangle> Zonas = new Dictionary<string, Rectangle>
        {
            ["motor"] = new Rectangle(200, 120, 240, 170),
            ["filtros"] = new Rectangle(30, 30, 170, 70),
            ["distribucion"] = new Rectangle(215, 30, 210, 70),
            ["electrico"] = new Rectangle(430, 30, 170, 70),
            ["combustible"] = new Rectangle(30, 130, 150, 80),
            ["escape"] = new Rectangle(30, 240, 150, 110),
            ["lubricacion"] = new Rectangle(200, 310, 240, 70),
            ["enfriamiento"] = new Rectangle(460, 130, 150, 110),
            ["transmision"] = new Rectangle(460, 270, 150, 100),
        };

        private readonly CatalogoService _servicio = new CatalogoService();
        private readonly PersistenciaService _persistencia = new PersistenciaService(PersistenciaService.RutaPorDefecto());

        private readonly TextBox _txtBuscar = new TextBox { Width = 220 };
        private readonly ComboBox _cmbModo = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DataGridView _grilla = new DataGridView();
        private readonly TextBox _txtDetalle = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, BackColor = Color.White };
        private readonly PictureBox _imagen = new PictureBox { Dock = DockStyle.Top, Height = 280, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
        private readonly Label _lblEstado = new Label { Dock = DockStyle.Bottom, Height = 24, TextAlign = ContentAlignment.MiddleLeft, BorderStyle = BorderStyle.Fixed3D };
        private Image _imagenBase;

        public FormularioPrincipal()
        {
            Text = "Catálogo de Repuestos Automotrices";
            Width = 1200;
            Height = 700;
            MinimumSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            ConstruirInterfaz();
            CargarImagenBase();
            CargarCatalogoInicial();
            MostrarListado(_servicio.ListarOrdenado(), "Listado completo ordenado por categoría y nombre");
        }

        private void ConstruirInterfaz()
        {
            var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(6), WrapContents = false };
            _cmbModo.Items.AddRange(new object[] { "Número de parte", "Fabricante", "Texto libre" });
            _cmbModo.SelectedIndex = 0;
            _txtBuscar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Buscar(); }
            };

            barra.Controls.Add(new Label { Text = "Buscar:", AutoSize = false, Width = 50, Height = 28, TextAlign = ContentAlignment.MiddleLeft });
            barra.Controls.Add(_txtBuscar);
            barra.Controls.Add(_cmbModo);
            barra.Controls.Add(Boton("Buscar", (s, e) => Buscar()));
            barra.Controls.Add(Boton("Ver todo", (s, e) =>
            {
                _txtBuscar.Clear();
                MostrarListado(_servicio.ListarOrdenado(), "Listado completo ordenado por categoría y nombre");
            }));
            barra.Controls.Add(Boton("Nuevo", (s, e) => Nuevo()));
            barra.Controls.Add(Boton("Editar", (s, e) => Editar()));
            barra.Controls.Add(Boton("Eliminar", (s, e) => Eliminar()));
            barra.Controls.Add(Boton("Benchmark / Estadísticas", (s, e) => new FormularioAnalisis(_servicio).ShowDialog(this), 170));
            barra.Controls.Add(Boton("Guardar", (s, e) => Guardar()));

            _grilla.Dock = DockStyle.Fill;
            _grilla.ReadOnly = true;
            _grilla.AllowUserToAddRows = false;
            _grilla.AllowUserToDeleteRows = false;
            _grilla.MultiSelect = false;
            _grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grilla.RowHeadersVisible = false;
            _grilla.BackgroundColor = Color.White;
            foreach (var col in new[] { "Categoría", "Nombre", "N° Parte", "Fabricante", "Stock", "Ubicación" })
                _grilla.Columns.Add(col, col);
            _grilla.SelectionChanged += (s, e) => MostrarDetalle(Seleccionado());

            var panelDerecho = new Panel { Dock = DockStyle.Fill };
            panelDerecho.Controls.Add(_txtDetalle);
            panelDerecho.Controls.Add(_imagen);

            var split = new SplitContainer { Dock = DockStyle.Fill };
            split.Panel1.Controls.Add(_grilla);
            split.Panel2.Controls.Add(panelDerecho);
            Load += (s, e) => split.SplitterDistance = (int)(split.Width * 0.58);

            Controls.Add(split);
            Controls.Add(barra);
            Controls.Add(_lblEstado);
        }

        private static Button Boton(string texto, EventHandler accion, int ancho = 80)
        {
            var b = new Button { Text = texto, Width = ancho, Height = 28 };
            b.Click += accion;
            return b;
        }

        private void CargarImagenBase()
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "Assets", "diagrama_motor.png");
            if (File.Exists(ruta))
            {
                using var fs = File.OpenRead(ruta);
                _imagenBase = new Bitmap(fs);
                _imagen.Image = _imagenBase;
            }
        }

        private void CargarCatalogoInicial()
        {
            try
            {
                int rechazados = _servicio.CargarLote(_persistencia.Cargar());
                if (rechazados > 0)
                    MessageBox.Show($"{rechazados} registro(s) del archivo inicial fueron rechazados por inválidos o duplicados.", Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el catálogo inicial: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MostrarListado(List<Repuesto> lista, string descripcion, string seleccionar = null)
        {
            _grilla.Rows.Clear();
            foreach (var r in lista)
            {
                int i = _grilla.Rows.Add(r.Categoria, r.Nombre, r.NumeroParte, r.Fabricante, r.Stock, r.Ubicacion);
                _grilla.Rows[i].Tag = r;
            }
            _grilla.ClearSelection();
            if (seleccionar != null)
            {
                foreach (DataGridViewRow fila in _grilla.Rows)
                    if (((Repuesto)fila.Tag).NumeroParte == seleccionar)
                    {
                        fila.Selected = true;
                        _grilla.CurrentCell = fila.Cells[0];
                        break;
                    }
            }
            else if (_grilla.Rows.Count > 0)
            {
                _grilla.Rows[0].Selected = true;
            }
            MostrarDetalle(Seleccionado());
            _lblEstado.Text = $" {descripcion} | Mostrando {lista.Count} de {_servicio.Cantidad} repuestos";
        }

        private Repuesto Seleccionado() =>
            _grilla.SelectedRows.Count > 0 ? _grilla.SelectedRows[0].Tag as Repuesto : null;

        private void MostrarDetalle(Repuesto r)
        {
            if (r == null)
            {
                _txtDetalle.Text = "Seleccione un repuesto para ver su detalle técnico y compatibilidad.";
                _imagen.Image = _imagenBase;
                return;
            }
            var sb = new StringBuilder();
            sb.AppendLine($"N° de parte: {r.NumeroParte}");
            sb.AppendLine($"Nombre: {r.Nombre}");
            sb.AppendLine($"Fabricante: {r.Fabricante}");
            sb.AppendLine($"Categoría: {r.Categoria}");
            sb.AppendLine($"Stock: {r.Stock}   Ubicación: {r.Ubicacion}");
            sb.AppendLine();
            sb.AppendLine("Especificaciones técnicas:");
            sb.AppendLine(string.IsNullOrWhiteSpace(r.Especificaciones) ? "(sin especificaciones)" : r.Especificaciones);
            sb.AppendLine();
            sb.AppendLine("Compatibilidad:");
            if (r.Compatibilidades.Count == 0) sb.AppendLine("(sin compatibilidad registrada)");
            foreach (var c in r.Compatibilidades) sb.AppendLine(" • " + c);
            _txtDetalle.Text = sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
            ActualizarImagen(r.Categoria);
        }

        private static string Clave(string texto)
        {
            var d = (texto ?? "").Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            return new string(d.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        }

        private void ActualizarImagen(string categoria)
        {
            if (_imagenBase == null) return;
            if (!Zonas.TryGetValue(Clave(categoria), out var zona))
            {
                _imagen.Image = _imagenBase;
                return;
            }
            var copia = new Bitmap(_imagenBase);
            using (var g = Graphics.FromImage(copia))
            using (var relleno = new SolidBrush(Color.FromArgb(110, 255, 140, 0)))
            using (var borde = new Pen(Color.OrangeRed, 4))
            {
                g.FillRectangle(relleno, zona);
                g.DrawRectangle(borde, zona);
            }
            var anterior = _imagen.Image;
            _imagen.Image = copia;
            if (anterior != null && anterior != _imagenBase) anterior.Dispose();
        }

        private void Buscar()
        {
            string texto = _txtBuscar.Text;
            if (string.IsNullOrWhiteSpace(texto))
            {
                MostrarListado(_servicio.ListarOrdenado(), "Búsqueda vacía: se muestra el listado completo");
                return;
            }
            switch (_cmbModo.SelectedIndex)
            {
                case 0:
                    var r = _servicio.BuscarPorNumeroParte(texto);
                    MostrarListado(r == null ? new List<Repuesto>() : new List<Repuesto> { r },
                        r == null ? $"No existe el número de parte '{Repuesto.NormalizarNumeroParte(texto)}'" : "Búsqueda por número de parte");
                    break;
                case 1:
                    MostrarListado(_servicio.BuscarPorFabricante(texto), "Búsqueda por fabricante");
                    break;
                default:
                    MostrarListado(_servicio.Filtrar(texto), "Filtro por texto");
                    break;
            }
        }

        private void Nuevo()
        {
            using var f = new FormularioRepuesto(r =>
            {
                try { _servicio.Registrar(r); return null; }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException) { return ex.Message; }
            }, null);
            if (f.ShowDialog(this) == DialogResult.OK)
                MostrarListado(_servicio.ListarOrdenado(), "Repuesto registrado", f.Resultado.NumeroParte);
        }

        private void Editar()
        {
            var actual = Seleccionado();
            if (actual == null) { MessageBox.Show("Seleccione un repuesto de la grilla.", Text); return; }
            string numeroOriginal = actual.NumeroParte;
            using var f = new FormularioRepuesto(r =>
            {
                try { _servicio.Editar(numeroOriginal, r); return null; }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException) { return ex.Message; }
            }, actual);
            if (f.ShowDialog(this) == DialogResult.OK)
                MostrarListado(_servicio.ListarOrdenado(), "Repuesto modificado", f.Resultado.NumeroParte);
        }

        private void Eliminar()
        {
            var actual = Seleccionado();
            if (actual == null) { MessageBox.Show("Seleccione un repuesto de la grilla.", Text); return; }
            if (MessageBox.Show($"¿Eliminar {actual.NumeroParte} - {actual.Nombre}?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _servicio.Eliminar(actual.NumeroParte);
            MostrarListado(_servicio.ListarOrdenado(), "Repuesto eliminado");
        }

        private void Guardar()
        {
            try
            {
                _persistencia.Guardar(_servicio.ListarOrdenado());
                MessageBox.Show("Catálogo guardado en " + _persistencia.RutaArchivo, Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
