using CatalogoRepuestos.Models;
using CatalogoRepuestos.Services;

namespace CatalogoRepuestos.UI
{
    /// <summary>Estadísticas internas de la tabla hash y módulo de benchmark Hash vs AVL vs secuencial.</summary>
    public class FormularioAnalisis : Form
    {
        private readonly CatalogoService _servicio;
        private readonly ComboBox _cmbN = new ComboBox { Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button _btnEjecutar = new Button { Text = "Ejecutar benchmark", Width = 140, Height = 28 };
        private readonly Label _lblEstado = new Label { AutoSize = true, Padding = new Padding(6, 6, 0, 0) };
        private readonly DataGridView _grilla = new DataGridView();
        private readonly TextBox _txtHash = new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, BackColor = Color.White };

        public FormularioAnalisis(CatalogoService servicio)
        {
            _servicio = servicio;
            Text = "Análisis: estadísticas de la tabla hash y benchmark";
            Width = 1000;
            Height = 560;
            StartPosition = FormStartPosition.CenterParent;

            var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(6) };
            _cmbN.Items.AddRange(new object[] { 1000, 10000, 50000 });
            _cmbN.SelectedIndex = 0;
            barra.Controls.Add(new Label { Text = "N registros:", Width = 75, Height = 28, TextAlign = ContentAlignment.MiddleLeft });
            barra.Controls.Add(_cmbN);
            barra.Controls.Add(_btnEjecutar);
            barra.Controls.Add(_lblEstado);
            _btnEjecutar.Click += async (s, e) => await EjecutarAsync();

            _grilla.Dock = DockStyle.Fill;
            _grilla.ReadOnly = true;
            _grilla.AllowUserToAddRows = false;
            _grilla.RowHeadersVisible = false;
            _grilla.BackgroundColor = Color.White;
            _grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (var c in new[] { "N", "Búsquedas", "Insertar Hash (ms)", "Insertar AVL (ms)", "Buscar Hash (ms)",
                                      "Buscar AVL (ms)", "Buscar Secuencial (ms)", "Altura AVL", "Ticks Hash/AVL/Sec." })
                _grilla.Columns.Add(c, c);

            var grupoResultados = new GroupBox { Text = "Resultados (tiempo total de las búsquedas)", Dock = DockStyle.Fill };
            grupoResultados.Controls.Add(_grilla);
            var grupoHash = new GroupBox { Text = "Estadísticas internas de la tabla hash del catálogo actual", Dock = DockStyle.Bottom, Height = 170 };
            grupoHash.Controls.Add(_txtHash);

            Controls.Add(grupoResultados);
            Controls.Add(grupoHash);
            Controls.Add(barra);

            _txtHash.Text = _servicio.ObtenerEstadisticasHash().ToString();
        }

        private async Task EjecutarAsync()
        {
            int n = (int)_cmbN.SelectedItem;
            _btnEjecutar.Enabled = false;
            _lblEstado.Text = $"Ejecutando con N = {n:N0}...";
            try
            {
                var r = await Task.Run(() => new BenchmarkService().Ejecutar(n));
                _grilla.Rows.Add(r.N.ToString("N0"), r.Busquedas, r.InsercionHashMs.ToString("F3"), r.InsercionAvlMs.ToString("F3"),
                    r.BusquedaHashMs.ToString("F3"), r.BusquedaAvlMs.ToString("F3"), r.BusquedaSecuencialMs.ToString("F3"),
                    r.AlturaArbol, $"{r.BusquedaHashTicks}/{r.BusquedaAvlTicks}/{r.BusquedaSecuencialTicks}");
                _txtHash.Text = "Tabla hash del último benchmark:\r\n" + r.Hash + "\r\n\r\nCatálogo actual:\r\n" + _servicio.ObtenerEstadisticasHash();
                _lblEstado.Text = "Listo.";
            }
            catch (Exception ex)
            {
                _lblEstado.Text = "Error: " + ex.Message;
            }
            finally
            {
                _btnEjecutar.Enabled = true;
            }
        }
    }
}
