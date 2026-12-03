using DATOS;
using ENTIDADES;
using LOGICA;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PRESENTACION
{
    public partial class FrmArticulos : Form
    {
        private readonly ArticuloService articuloService;
        private readonly ProveedorService proveedorService;
        private readonly Validacion validacion = new Validacion();
        private readonly ServicioRepuestoService servicioRepuestoService;
        private List<Articulo> articulos = new List<Articulo>();
        private List<Proveedor> proveedores = new List<Proveedor>();

        private bool editando;
        private int articuloIdSeleccionado;

        public FrmArticulos()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            var proveedorRepository = new ProveedorRepository();
            servicioRepuestoService = new ServicioRepuestoService(new ServicioRepuestoRepository());
            proveedorService = new ProveedorService(proveedorRepository);
            articuloService = new ArticuloService(new ArticuloRepository(), proveedorRepository);
            ConfigurarInteraccion();
            Load += (s, e) => CargarTodo();
        }

        private void ConfigurarInteraccion()
        {
            cmbTipo.SelectedIndex = 0;
            cmbIva.SelectedItem = "19";
            cmbFiltroTipo.SelectedIndex = 0;
            ConfigurarCamposTipo();

            btnGuardar.Click += Guardar_Click;
            btnNuevo.Click += (s, e) => LimpiarFormulario();
            btnEliminar.Click += Eliminar_Click;
            btnProveedores.Click += GestionarProveedores_Click;
            editorArticulo.Visible = SesionActual.EsAdministrador;
            btnAsociarKit.Click += AsociarKit_Click;
            btnQuitarKit.Click += QuitarKit_Click;
            cmbTipo.SelectedIndexChanged += (s, e) => ConfigurarCamposTipo();
            txtBuscar.TextChanged += (s, e) => AplicarFiltro();
            cmbFiltroTipo.SelectedIndexChanged += (s, e) => AplicarFiltro();
            txtStock.KeyPress += NumeroDecimal_KeyPress;
            txtDuracion.KeyPress += SoloDigitos_KeyPress;
            grid.CellFormatting += Grid_CellFormatting;
            grid.CellClick += (s, e) => Grid_SelectionChanged(s, EventArgs.Empty);
            EstiloUI.ConectarTabla(grid);
        }

        private void CargarTodo()
        {
            try
            {
                articulos = articuloService.Consultar();
                if (SesionActual.EsAdministrador) CargarProveedores();
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudieron cargar los artículos o proveedores. " + ex.Message,
                    "Error de consulta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProveedores()
        {
            try
            {
                string nitActual = cmbProveedor.SelectedValue == null ? null : cmbProveedor.SelectedValue.ToString();
                proveedores = proveedorService.Consultar();
                cmbProveedor.DataSource = null;
                cmbProveedor.DataSource = proveedores.Select(p => new ProveedorOpcion(p)).ToList();
                cmbProveedor.DisplayMember = "Texto";
                cmbProveedor.ValueMember = "Nit";
                if (nitActual != null && proveedores.Any(p => p.Nit == nitActual)) cmbProveedor.SelectedValue = nitActual;
                else cmbProveedor.SelectedIndex = proveedores.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                proveedores = new List<Proveedor>();
                cmbProveedor.DataSource = null;
                MessageBox.Show(this, "No se pudieron cargar los proveedores. " + ex.Message,
                    "Error de consulta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarFiltro()
        {
            if (grid == null) return;
            string nombre = txtBuscar == null ? string.Empty : txtBuscar.Text.Trim();
            string tipo = cmbFiltroTipo == null || cmbFiltroTipo.SelectedItem == null ? "Todos" : cmbFiltroTipo.Text;
            IEnumerable<Articulo> lista = articulos;
            if (nombre.Length > 0) lista = lista.Where(a => a.Nombre.IndexOf(nombre, StringComparison.OrdinalIgnoreCase) >= 0);
            if (tipo != "Todos") lista = lista.Where(a => TipoDe(a) == tipo);
            grid.DataSource = lista.Select(ArticuloFila.Crear).ToList();
        }

        private void ConfigurarCamposTipo()
        {
            if (cmbTipo == null) return;
            bool esRepuesto = cmbTipo.Text == "Repuesto";
            lblStock.Enabled = esRepuesto;
            txtStock.Enabled = esRepuesto;
            lblProveedor.Enabled = esRepuesto;
            cmbProveedor.Enabled = esRepuesto;
            lblDuracion.Enabled = !esRepuesto;
            txtDuracion.Enabled = !esRepuesto;
            txtDescripcion.Enabled = !esRepuesto;
            if (esRepuesto)
            {
                txtDuracion.Clear();
                txtDescripcion.Clear();
            }
            else
            {
                txtStock.Clear();
                cmbProveedor.SelectedIndex = -1;
            }
            pnlKitServicio.Visible = !esRepuesto && editando && articuloIdSeleccionado > 0;
            if (pnlKitServicio.Visible) CargarKitServicio(articuloIdSeleccionado);
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;
            decimal precio;
            if (!decimal.TryParse(txtPrecio.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out precio))
            {
                MessageBox.Show(this, "Escribe un precio válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal cantidad = 0m;
            int duracion = 0;
            bool numerico = cmbTipo.Text == "Repuesto"
                ? decimal.TryParse(txtStock.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out cantidad)
                : int.TryParse(txtDuracion.Text, out duracion);
            if (!numerico)
            {
                MessageBox.Show(this, "La cantidad y la duración deben ser números enteros dentro del rango permitido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            double iva = Convert.ToDouble(cmbIva.Text, CultureInfo.InvariantCulture);
            string nit = cmbTipo.Text == "Repuesto" && cmbProveedor.SelectedValue != null ? cmbProveedor.SelectedValue.ToString() : null;
            string descripcion = cmbTipo.Text == "Servicio" ? TextoOpcional(txtDescripcion) : null;

            string resultado = editando
                ? articuloService.Modificar(articuloIdSeleccionado, txtNombre.Text.Trim(), (double)precio, iva,
                    cmbTipo.Text, cantidad, descripcion, duracion, nit)
                : articuloService.Guardar(txtNombre.Text.Trim(), (double)precio, iva,
                    cmbTipo.Text, cantidad, descripcion, duracion, nit);
            bool correcto = resultado.StartsWith("Se registró el artículo", StringComparison.OrdinalIgnoreCase) ||
                            resultado.StartsWith("El artículo se modificó", StringComparison.OrdinalIgnoreCase);
            MessageBox.Show(this, resultado, correcto ? "Inventario" : "No se pudo guardar", MessageBoxButtons.OK,
                correcto ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (correcto) { CargarTodo(); LimpiarFormulario(); }
        }

        private bool ValidarFormulario()
        {
            bool valido = true;
            valido &= !validacion.ValidarCampoVacioEspecifico(txtNombre, errores);
            valido &= !validacion.ValidarCampoVacioEspecifico(txtPrecio, errores);
            valido &= !validacion.ValidarCampoVacioEspecificoCombo(cmbTipo, errores);
            valido &= !validacion.ValidarCampoVacioEspecificoCombo(cmbIva, errores);
            if (!validacion.ValidarCampoNumero(txtPrecio, errores)) valido = false;
            if (cmbTipo.Text == "Repuesto")
            {
                valido &= !validacion.ValidarCampoVacioEspecifico(txtStock, errores);
                valido &= !validacion.ValidarCampoVacioEspecificoCombo(cmbProveedor, errores);
                if (!validacion.ValidarCampoNumero(txtStock, errores)) valido = false;
            }
            else if (cmbTipo.Text == "Servicio")
            {
                valido &= !validacion.ValidarCampoVacioEspecifico(txtDuracion, errores);
                if (!validacion.ValidarCampoNumero(txtDuracion, errores)) valido = false;
            }
            if (!valido) MessageBox.Show(this, "Completa los campos obligatorios y verifica sus valores.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return valido;
        }

        private void Eliminar_Click(object sender, EventArgs e)
        {
            Articulo articulo = grid.SelectedRows.Count == 0 ? null : (grid.SelectedRows[0].DataBoundItem as ArticuloFila)?.Original;
            if (articulo == null) return;
            if (MessageBox.Show(this, "¿Eliminar el artículo seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            string resultado = articuloService.Eliminar(articulo.ArticuloId);
            bool correcto = resultado.StartsWith("El artículo se eliminó", StringComparison.OrdinalIgnoreCase);
            MessageBox.Show(this, resultado, correcto ? "Inventario" : "No se pudo eliminar", MessageBoxButtons.OK,
                correcto ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (correcto) { CargarTodo(); LimpiarFormulario(); }
        }

        private void GestionarProveedores_Click(object sender, EventArgs e)
        {
            try { SesionActual.ExigirAdministrador(); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Acceso a proveedores", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var formulario = new FrmProveedores()) formulario.ShowDialog(this);
            CargarProveedores();
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            Articulo articulo = grid.SelectedRows.Count == 0 ? null : (grid.SelectedRows[0].DataBoundItem as ArticuloFila)?.Original;
            if (articulo == null) return;
            editando = true;
            articuloIdSeleccionado = articulo.ArticuloId;
            cmbTipo.Enabled = false;
            txtNombre.Text = articulo.Nombre;
            txtPrecio.Text = articulo.PrecioVenta.ToString("0.00", CultureInfo.CurrentCulture);
            cmbIva.SelectedItem = articulo.PorcentajeIVA.ToString("0.##", CultureInfo.InvariantCulture);
            cmbTipo.SelectedItem = TipoDe(articulo);
            ConfigurarCamposTipo();
            if (articulo is Repuesto repuesto)
            {
                txtStock.Text = repuesto.Cantidad.ToString("0.##", CultureInfo.CurrentCulture);
                if (repuesto.Proveedor != null) cmbProveedor.SelectedValue = repuesto.Proveedor.Nit;
            }
            else if (articulo is Servicio servicio)
            {
                txtDuracion.Text = servicio.Duracion.ToString(CultureInfo.InvariantCulture);
                txtDescripcion.Text = servicio.Descripcion;
            }
            btnGuardar.Text = "Actualizar";
            if (articulo is Servicio) CargarKitServicio(articulo.ArticuloId);
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ArticuloFila fila = grid.Rows[e.RowIndex].DataBoundItem as ArticuloFila;
            if (fila == null) return;
            if (fila.Tipo == "Repuesto" && fila.StockValue <= 5)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 242, 204);
                if (grid.Columns[e.ColumnIndex].DataPropertyName == "Stock")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(150, 45, 25);
                    e.CellStyle.Font = new Font(grid.Font, FontStyle.Bold);
                }
            }
        }

        private void LimpiarFormulario()
        {
            editando = false;
            articuloIdSeleccionado = 0;
            cmbTipo.Enabled = true;
            txtNombre.Clear(); txtPrecio.Clear(); txtStock.Clear(); txtDuracion.Clear(); txtDescripcion.Clear();
            cmbTipo.SelectedItem = "Repuesto";
            cmbIva.SelectedItem = "19";
            cmbProveedor.SelectedIndex = proveedores.Count > 0 ? 0 : -1;
            btnGuardar.Text = "Guardar";
            pnlKitServicio.Visible = false;
            gridKit.DataSource = null;
            foreach (Control control in new Control[] { txtNombre, txtPrecio, txtStock, txtDuracion, cmbTipo, cmbIva, cmbProveedor }) errores.SetError(control, string.Empty);
            grid.ClearSelection();
            txtNombre.Focus();
        }

        private void CargarKitServicio(int servicioId)
        {
            try
            {
                gridKit.DataSource = null;
                gridKit.DataSource = servicioRepuestoService.ConsultarPorServicio(servicioId)
                    .Select(x => new KitFila { RepuestoArticuloId = x.RepuestoArticuloId, NombreRepuesto = x.NombreRepuesto,
                        CantidadSugerida = x.CantidadSugerida }).ToList();
                cmbRepuestoKit.DataSource = null;
                cmbRepuestoKit.DisplayMember = "Texto";
                cmbRepuestoKit.ValueMember = "Id";
                cmbRepuestoKit.DataSource = articulos.OfType<Repuesto>()
                    .Select(x => new ArticuloOpcion { Id = x.ArticuloId, Texto = x.Nombre + " · stock " + x.Cantidad.ToString("0.##") })
                    .ToList();
                if (cmbRepuestoKit.Items.Count > 0) cmbRepuestoKit.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudo consultar el kit del servicio. " + ex.Message, "Kit de servicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AsociarKit_Click(object sender, EventArgs e)
        {
            if (!editando || articuloIdSeleccionado <= 0 || cmbTipo.Text != "Servicio")
            {
                MessageBox.Show(this, "Guarda primero el servicio y selecciónalo para configurar su kit.", "Kit de servicio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cmbRepuestoKit.SelectedValue == null)
            {
                MessageBox.Show(this, "Registra y selecciona un repuesto antes de asociarlo.", "Kit de servicio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                servicioRepuestoService.Asociar(articuloIdSeleccionado, Convert.ToInt32(cmbRepuestoKit.SelectedValue), nudCantidadKit.Value);
                CargarKitServicio(articuloIdSeleccionado);
            }
            catch (Exception ex) { MessageBox.Show(this, "No se pudo asociar el repuesto. " + ex.Message, "Kit de servicio", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void QuitarKit_Click(object sender, EventArgs e)
        {
            KitFila fila = gridKit.CurrentRow == null ? null : gridKit.CurrentRow.DataBoundItem as KitFila;
            if (fila == null) return;
            try
            {
                servicioRepuestoService.Desasociar(articuloIdSeleccionado, fila.RepuestoArticuloId);
                CargarKitServicio(articuloIdSeleccionado);
            }
            catch (Exception ex) { MessageBox.Show(this, "No se pudo quitar el repuesto del kit. " + ex.Message, "Kit de servicio", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static string TipoDe(Articulo articulo)
        {
            return articulo is Repuesto ? "Repuesto" : "Servicio";
        }

        private static void SoloDigitos_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private static void NumeroDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox campo = sender as TextBox;
            char separador = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == separador && campo != null && !campo.Text.Contains(separador)) return;
            e.Handled = true;
        }

        private static string TextoOpcional(TextBox control)
        {
            return string.IsNullOrWhiteSpace(control.Text) ? null : control.Text.Trim();
        }

        private sealed class ProveedorOpcion
        {
            public ProveedorOpcion(Proveedor proveedor)
            {
                Nit = proveedor.Nit;
                Texto = proveedor.RazonSocial + " — " + proveedor.Nit;
            }
            public string Nit { get; private set; }
            public string Texto { get; private set; }
        }

        private sealed class ArticuloOpcion
        {
            public int Id { get; set; }
            public string Texto { get; set; }
        }

        private sealed class KitFila
        {
            public int RepuestoArticuloId { get; set; }
            public string NombreRepuesto { get; set; }
            public decimal CantidadSugerida { get; set; }
        }

        private sealed class ArticuloFila
        {
            public int ArticuloId { get; set; }
            public string Nombre { get; set; }
            public string Tipo { get; set; }
            public decimal Precio { get; set; }
            public decimal PorcentajeIVA { get; set; }
            public object Stock { get; set; }
            public decimal StockValue { get; set; }
            public object Duracion { get; set; }
            public string Proveedor { get; set; }
            public string Descripcion { get; set; }
            public Articulo Original { get; set; }

            public static ArticuloFila Crear(Articulo articulo)
            {
                var fila = new ArticuloFila
                {
                    ArticuloId = articulo.ArticuloId, Nombre = articulo.Nombre, Tipo = TipoDe(articulo),
                    Precio = articulo.PrecioVenta, PorcentajeIVA = articulo.PorcentajeIVA,
                    Original = articulo
                };
                if (articulo is Repuesto repuesto)
                {
                    fila.Stock = repuesto.Cantidad;
                    fila.StockValue = repuesto.Cantidad;
                    fila.Proveedor = repuesto.Proveedor == null ? string.Empty : repuesto.Proveedor.RazonSocial ?? repuesto.Proveedor.Nit;
                }
                else if (articulo is Servicio servicio)
                {
                    fila.Duracion = servicio.Duracion;
                    fila.Descripcion = servicio.Descripcion;
                }
                return fila;
            }
        }
    }
}
