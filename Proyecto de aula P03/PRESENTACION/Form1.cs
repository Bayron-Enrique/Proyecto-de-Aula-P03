
using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ENTIDADES;
using LOGICA;
using DATOS;

namespace PRESENTACION
{
    public partial class Form1 : Form
    {
        FrmPanel frmPanel;

        // AGREGADO: botones de los modulos faltantes
        private Button btnArticulosMenu;
        private Button btnFacturacionMenu;
        private Button btnEmpleadosMenu;
        private Button btnProveedoresMenu;
        private Button btnMantenimientoMenu;
        private Button btnCerrarSesionMenu;
        private Label labelUsuario;
        private Panel separadorCierre;
        private bool cambiandoVista;
        private bool cerrandoForm;
        private int anchoInicialSidebar;
        private int anchoObjetivoSidebar;
        private readonly Stopwatch relojAnimacionSidebar = new Stopwatch();
        private readonly Empleado empleadoAutenticado;
        public event EventHandler SolicitarCierreSesion;
        public Empleado UsuarioActual { get { return empleadoAutenticado; } }

        public Form1()
            : this(null)
        {
        }

        public Form1(Empleado empleado)
        {
            InitializeComponent();
            ConfigurarTituloMarca();
            empleadoAutenticado = empleado;
            PrepararMenuLateral();
            CrearBotonesAdicionales();
            MostrarEmpleadoAutenticado();
            Load += (s, e) => MostrarPanelDashboard();
            Shown += (s, e) =>
            {
                sidebar.AutoScrollPosition = Point.Empty;
                AjustarAnchoMenu(sidebar.ClientSize.Width);
            };
            FormClosing += (s, e) => cerrandoForm = true;
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern bool SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(IntPtr hWnd, IntPtr rectangulo, IntPtr region, uint opciones);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int WM_SETREDRAW = 0x000B;
        private const int HT_CAPTION = 0x2;
        private const uint RDW_INVALIDATE = 0x0001;
        private const uint RDW_ERASE = 0x0004;
        private const uint RDW_ALLCHILDREN = 0x0080;
        private const uint RDW_FRAME = 0x0400;

        Color colorNormal = Color.FromArgb(23, 24, 29);
        Color colorActivo = Color.FromArgb(29, 78, 216);

        private void Menu_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnAgenda);
            AbrirModulo(() => new FrmAgenda());
        }

        private void sidebarTransition_Tick(object sender, EventArgs e)
        {
            double progreso = Math.Min(1d, relojAnimacionSidebar.Elapsed.TotalMilliseconds / 240d);
            double avance = 1d - Math.Pow(1d - progreso, 3d);
            int nuevoAncho = (int)Math.Round(anchoInicialSidebar +
                (anchoObjetivoSidebar - anchoInicialSidebar) * avance);

            if (sidebar.Width != nuevoAncho)
                sidebar.Width = nuevoAncho;

            if (progreso >= 1d)
            {
                sidebar.Width = anchoObjetivoSidebar;
                sidebarTransition.Stop();
                relojAnimacionSidebar.Stop();
            }
        }

        private void RellenarTexto()
        {
            button2.Text = "             Panel";
            btnAgenda.Text = "            Agenda";
            btnServicio.Text = "            Facturación y Cotiz.";
            btnVehiculos.Text = "            Vehiculos";
            btnClientes.Text = "           Clientes";

            // AGREGADO
            btnArticulosMenu.Text = "           Inventario";
            btnEmpleadosMenu.Text = "           Empleados y cargos";
            btnProveedoresMenu.Text = "           Proveedores";
            btnMantenimientoMenu.Text = "           Mantenimiento";
            btnCerrarSesionMenu.Text = "            Cerrar sesión";
        }

        private void btnHam_Click(object sender, EventArgs e)
        {
            anchoInicialSidebar = sidebar.Width;
            anchoObjetivoSidebar = sidebar.Width > 57 ? 57 : 251;
            relojAnimacionSidebar.Restart();
            sidebarTransition.Start();
        }

        private void ConfigurarTituloMarca()
        {
            label2.Text = "GOT-";
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(23, 24, 29);
            lblAuto.Text = "AUTO";
            lblAuto.Font = label2.Font;
            lblAuto.ForeColor = Color.FromArgb(29, 78, 216);
            lblAuto.Location = new Point(label2.Right + 1, label2.Top);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {

            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {

                this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
                this.WindowState = FormWindowState.Maximized;

            }
            else
            {
                this.WindowState = FormWindowState.Normal;

            }
        }

        private void pnBarraSuperior_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();

                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void pnBarraSuperior_MouseUp(object sender, MouseEventArgs e)
        {
            pnBarraSuperior.Cursor = Cursors.Default;
        }


        private void PintarBotonActivo(Button activo)
        {
            Button[] botones = { button2, btnAgenda, btnServicio, btnVehiculos, btnClientes, btnConfiguracion,
                btnArticulosMenu, btnFacturacionMenu, btnEmpleadosMenu, btnProveedoresMenu, btnMantenimientoMenu, btnCerrarSesionMenu };
            foreach (Button boton in botones)
            {
                if (boton == null) continue;
                boton.BackColor = colorNormal;
                boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
            }
            activo.BackColor = colorActivo;
            activo.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 99, 235);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(button2);
            MostrarPanelDashboard();
        }

        private void btnServicio_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnServicio);
            AbrirModulo(() => new FrmFacturacion());
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnVehiculos);

            // AGREGADO
            AbrirModulo(() => new FrmVehiculos());
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnClientes);

            // AGREGADO
            AbrirModulo(() => new FrmClientes());
        }

        // ==========================================
        // AGREGADO: CREAR LOS BOTONES FALTANTES
        // ==========================================

        private void CrearBotonesAdicionales()
        {
            btnFacturacionMenu = btnServicio;
            btnArticulosMenu = CrearBotonLateral(
                "btnArticulosMenu",
                "           Inventario",
                btnArticulosMenu_Click);

            btnEmpleadosMenu = CrearBotonLateral(
                "btnEmpleadosMenu",
                "           Empleados y cargos",
                btnEmpleadosMenu_Click);

            btnProveedoresMenu = CrearBotonLateral("btnProveedoresMenu", "           Proveedores", btnProveedoresMenu_Click);
            btnMantenimientoMenu = CrearBotonLateral("btnMantenimientoMenu", "           Mantenimiento", btnMantenimientoMenu_Click);
            btnCerrarSesionMenu = CrearBotonLateral("btnCerrarSesionMenu", "           Cerrar sesión", btnCerrarSesionMenu_Click);
            ActualizarAccesos();
            sidebar.Controls.SetChildIndex(btnCerrarSesionMenu.Parent, sidebar.Controls.Count - 1);
            separadorCierre = new Panel { Width = 251, Height = 10, Margin = Padding.Empty };
            sidebar.Controls.Add(separadorCierre);
            sidebar.Controls.SetChildIndex(separadorCierre, sidebar.Controls.Count - 2);
            btnCerrarSesionMenu.ForeColor = Color.White;
            sidebar.SizeChanged += (s, e) => AjustarAnchoMenu(sidebar.Width);
            UniformarBotones();
            AjustarAnchoMenu(sidebar.Width);
        }

        private void UniformarBotones()
        {
            Button[] botones = { button2, btnAgenda, btnServicio, btnVehiculos, btnClientes, btnArticulosMenu, btnEmpleadosMenu, btnProveedoresMenu, btnMantenimientoMenu, btnCerrarSesionMenu };
            string[] textos = { "Panel", "Agenda", "Facturación y Cotiz.", "Vehículos", "Clientes", "Inventario", "Empleados y cargos", "Proveedores", "Mantenimiento", "Cerrar sesión" };
            string[] iconos = { "\uE80F", "\uE787", "\uE8A5", "\uE804", "\uE77B", "\uE7B8", "\uE716", "\uE821", "\uE90F", "\uE8AC" };
            for (int i = 0; i < botones.Length; i++)
            {
                Button boton = botones[i];
                boton.Text = textos[i]; boton.Tag = textos[i];
                boton.Padding = new Padding(12, 0, 8, 0);
                boton.ImageAlign = ContentAlignment.MiddleLeft; boton.TextAlign = ContentAlignment.MiddleLeft;
                boton.TextImageRelation = TextImageRelation.ImageBeforeText;
                var icono = new Bitmap(32, 26);
                using (Graphics grafico = Graphics.FromImage(icono))
                using (var fuente = new Font("Segoe MDL2 Assets", 15F))
                    TextRenderer.DrawText(grafico, iconos[i], fuente, new Rectangle(0, 0, 26, 26), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                boton.Image = icono;
                boton.Disposed += (s, e) => icono.Dispose();
            }

            Image iconoPanel = CargarIcono("panel.png");
            if (iconoPanel != null)
            {
                button2.Image = iconoPanel;
                button2.Disposed += (s, e) => iconoPanel.Dispose();
            }

            Image iconoFactura = CargarIcono("facturacion.png");
            if (iconoFactura != null)
            {
                btnServicio.Image = iconoFactura;
                btnServicio.Disposed += (s, e) => iconoFactura.Dispose();
            }

            Image iconoClientes = CargarIcono("clientes.png");
            if (iconoClientes != null)
            {
                btnClientes.Image = iconoClientes;
                btnClientes.Disposed += (s, e) => iconoClientes.Dispose();
            }

            Image iconoEmpleados = CargarIcono("empleado.png");
            if (iconoEmpleados != null)
            {
                btnEmpleadosMenu.Image = iconoEmpleados;
                btnEmpleadosMenu.Disposed += (s, e) => iconoEmpleados.Dispose();
            }

            Image iconoCerrar = CargarIcono("cerrar-sesion.png");
            if (iconoCerrar != null)
            {
                btnCerrarSesionMenu.Image = iconoCerrar;
                btnCerrarSesionMenu.Disposed += (s, e) => iconoCerrar.Dispose();
            }

            Image iconoagenda = CargarIcono("agenda.png");
            if (iconoagenda != null)
            {
                btnAgenda.Image = iconoagenda;
                btnAgenda.Disposed += (s, e) => iconoagenda.Dispose();
            }

            Image iconoArticulos = CargarIcono("inventario.png");
            if (iconoArticulos != null)
            {
                btnArticulosMenu.Image = iconoArticulos;
                btnArticulosMenu.Disposed += (s, e) => iconoArticulos.Dispose();
            }
        }

        private Image CargarIcono(string nombre)
        {
            string ruta = System.IO.Path.Combine(
                Application.StartupPath,
                "Iconos",
                nombre
            );

            try
            {
                using (var original = Image.FromFile(ruta))
                {
                    // El espacio transparente a la derecha separa el icono del texto.
                    var imagen = new Bitmap(38, 26);
                    using (Graphics grafico = Graphics.FromImage(imagen))
                    {
                        grafico.Clear(Color.Transparent);
                        grafico.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        grafico.DrawImage(original, new Rectangle(0, 0, 26, 26));
                    }
                    return imagen;
                }
            }
            catch (Exception ex) when (ex is System.IO.IOException ||
                ex is UnauthorizedAccessException || ex is ArgumentException ||
                ex is OutOfMemoryException || ex is System.Runtime.InteropServices.ExternalException)
            {
                System.Diagnostics.Trace.TraceWarning("No se pudo cargar el icono {0}: {1}", nombre, ex.Message);
                return null; // Conservar el icono generado si falta la imagen o es invalida.
            }
        }

        private void PrepararMenuLateral()
        {
            sidebar.WrapContents = false;
            sidebar.AutoScroll = true;
            menuContainer.Height = 53;
            menuContainer.Margin = new Padding(0);
            menuContainer.Padding = Padding.Empty;
            btnConfiguracion.Visible = false;
            pnConfiguracion.Visible = false;
            btnServicio.Text = "           Facturación y Cotiz.";
            AjustarAnchoMenu(251);
        }

        private void AjustarAnchoMenu(int ancho)
        {
            sidebar.SuspendLayout();
            foreach (Control contenedor in sidebar.Controls)
            {
                contenedor.Width = ancho;
                contenedor.Margin = Padding.Empty;
                if (contenedor == menuContainer)
                {
                    menuContainer.Width = ancho;
                    pnAgenda.Location = Point.Empty;
                    pnAgenda.Margin = Padding.Empty;
                    pnAgenda.Width = ancho;
                    btnAgenda.Location = Point.Empty;
                    btnAgenda.Size = new Size(ancho, 53);
                }
                foreach (Control control in contenedor.Controls)
                {
                    Button boton = control as Button;
                    if (boton == null) continue;
                    boton.Location = Point.Empty;
                    boton.Size = new Size(ancho, 53);
                    boton.Padding = ancho < 150
                        ? new Padding(6, 0, 0, 0)
                        : new Padding(12, 0, 8, 0);
                    if (boton.Tag is string) boton.Text = ancho < 150 ? "" : (string)boton.Tag;
                }
            }
            if (btnAgenda.Tag is string) btnAgenda.Text = ancho < 150 ? "" : (string)btnAgenda.Tag;
            btnAgenda.Padding = ancho < 150
                ? new Padding(6, 0, 0, 0)
                : new Padding(12, 0, 8, 0);
            if (separadorCierre != null)
            {
                // Contar las opciones del perfil, incluso antes de mostrar el formulario:
                // Visible puede ser false porque el formulario padre aun esta oculto.
                Button[] opciones = { button2, btnAgenda, btnServicio, btnVehiculos,
                    btnClientes, btnArticulosMenu, btnEmpleadosMenu, btnProveedoresMenu,
                    btnMantenimientoMenu, btnCerrarSesionMenu };
                int altoOpciones = opciones
                    .Where(b => b != null && (SesionActual.EsAdministrador ||
                        (b != btnEmpleadosMenu && b != btnProveedoresMenu)))
                    .Sum(b => b.Parent.Height);
                separadorCierre.Height = Math.Max(10,
                    sidebar.ClientSize.Height - sidebar.Padding.Vertical - altoOpciones);
            }
            sidebar.ResumeLayout();
        }

        private Button CrearBotonLateral(
            string nombre,
            string texto,
            EventHandler eventoClick)
        {
            Panel panel = new Panel();

            panel.Name = "pn" + nombre;
            panel.Size = new Size(251, 53);
            panel.Margin = new Padding(0);
            panel.Cursor = Cursors.Hand;

            Button boton = new Button();

            boton.Name = nombre;
            boton.Text = texto;
            boton.BackColor = colorNormal;
            boton.ForeColor = Color.White;
            boton.Font = btnClientes.Font;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(40, 40, 40);

            boton.TextAlign = ContentAlignment.MiddleLeft;
            boton.Size = new Size(251, 53);
            boton.Location = Point.Empty;
            boton.Padding = new Padding(25, 0, 0, 0);
            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;

            boton.Click += eventoClick;

            panel.Controls.Add(boton);
            sidebar.Controls.Add(panel);

            // Colocar antes de Configuracion
            int indiceConfiguracion = sidebar.Controls.GetChildIndex(pnConfiguracion);
            if (indiceConfiguracion >= 0) sidebar.Controls.SetChildIndex(panel, indiceConfiguracion);

            return boton;
        }

        // ==========================================
        // AGREGADO: ABRIR FORMULARIOS HIJOS
        // ==========================================

        private void ActualizarAccesos()
        {
            btnEmpleadosMenu.Parent.Visible = btnProveedoresMenu.Parent.Visible = SesionActual.EsAdministrador;
            if (separadorCierre != null) AjustarAnchoMenu(sidebar.Width);
            if (labelUsuario != null) labelUsuario.Text = TextoUsuario();
        }

        private void AbrirModulo(Func<Form> crear, bool administrativo = false)
        {
            try
            {
                if (administrativo) SesionActual.ExigirAdministrador();
                else SesionActual.VerificarEmpleado();
                AbrirFormularioHijo(crear());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Acceso al módulo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { ActualizarAccesos(); }
        }

        private void AbrirFormularioHijo(Form formulario)
        {
            MdiClient areaContenido = Controls.OfType<MdiClient>().Single();
            IntPtr ventana = areaContenido.IsHandleCreated && areaContenido.Visible
                ? areaContenido.Handle
                : IntPtr.Zero;

            cambiandoVista = true;
            try
            {
                // Mantener el último dibujo mientras MDI cierra una vista y ajusta la siguiente.
                if (ventana != IntPtr.Zero) SendMessage(ventana, WM_SETREDRAW, 0, 0);

                foreach (Form hijo in MdiChildren.ToArray()) hijo.Close();
                frmPanel = formulario as FrmPanel;
                formulario.FormBorderStyle = FormBorderStyle.None;
                formulario.StartPosition = FormStartPosition.Manual;
                formulario.MdiParent = this;
                formulario.Bounds = areaContenido.ClientRectangle;
                formulario.Dock = DockStyle.Fill;
                formulario.FormClosed += Hijo_FormClosed;
                formulario.Show();
                areaContenido.PerformLayout();
                if (frmPanel != null) ActualizarDashboard();
            }
            finally
            {
                cambiandoVista = false;
                if (ventana != IntPtr.Zero && areaContenido.IsHandleCreated && areaContenido.Handle == ventana)
                {
                    SendMessage(ventana, WM_SETREDRAW, 1, 0);
                    RedrawWindow(ventana, IntPtr.Zero, IntPtr.Zero, RDW_INVALIDATE | RDW_ERASE | RDW_FRAME | RDW_ALLCHILDREN);
                }
            }
        }

        private void Hijo_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (ReferenceEquals(sender, frmPanel)) frmPanel = null;
            if (!cambiandoVista && !cerrandoForm && !IsDisposed) MostrarPanelDashboard();
        }

        private void MostrarPanelDashboard()
        {
            if (frmPanel != null && !frmPanel.IsDisposed)
            {
                frmPanel.Activate();
                ActualizarDashboard();
                return;
            }
            PintarBotonActivo(button2);
            var panel = new FrmPanel();
            panel.SolicitarActualizacion += ActualizarDashboard;
            panel.AbrirSeccion += NavegarDesdeDashboard;
            panel.AbrirCita += id =>
            {
                PintarBotonActivo(btnAgenda);
                AbrirModulo(() => new FrmAgenda(id));
            };
            AbrirFormularioHijo(panel);
        }

        private void NavegarDesdeDashboard(FrmPanel.Seccion destino)
        {
            switch (destino)
            {
                case FrmPanel.Seccion.Clientes: btnClientes_Click(this, EventArgs.Empty); break;
                case FrmPanel.Seccion.Vehiculos: btnVehiculos_Click(this, EventArgs.Empty); break;
                case FrmPanel.Seccion.Articulos: btnArticulosMenu_Click(this, EventArgs.Empty); break;
                case FrmPanel.Seccion.Agenda: Menu_Click(this, EventArgs.Empty); break;
                case FrmPanel.Seccion.Ventas: btnServicio_Click(this, EventArgs.Empty); break;
            }
        }

        public async void ActualizarDashboard()
        {
            FrmPanel panel = frmPanel;
            if (panel == null || panel.IsDisposed || panel.Actualizando) return;

            panel.EstablecerCarga(true);
            try
            {
                var datos = await Task.Run(() => new DashboardService().Cargar());
                if (!panel.IsDisposed) panel.MostrarResumen(datos);
            }
            catch (Exception ex)
            {
                if (!panel.IsDisposed) panel.MostrarError(ex.Message);
            }
            finally
            {
                if (!panel.IsDisposed) panel.EstablecerCarga(false);
                if (!IsDisposed) ActualizarAccesos();
            }
        }

        private void MostrarEmpleadoAutenticado()
        {
            labelUsuario = new Label { Text = TextoUsuario(), AutoSize = false, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleRight, Size = new Size(340, 32), Anchor = AnchorStyles.Top | AnchorStyles.Right, ForeColor = Color.FromArgb(23, 24, 29), Font = new Font("Segoe UI", 9F, FontStyle.Bold), Location = new Point(pnBarraSuperior.ClientSize.Width - 520, 10) };
            pnBarraSuperior.Controls.Add(labelUsuario);
            labelUsuario.BringToFront();
            var cambiarClave = new Button
            {
                Text = "Cambiar mi contraseña", AutoSize = false, Size = new Size(156, 32),
                Location = new Point(labelUsuario.Left - 164, labelUsuario.Top),
                Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat
            };
            cambiarClave.Click += (s, e) => CambiarMiClave();
            pnBarraSuperior.Controls.Add(cambiarClave);
            cambiarClave.BringToFront();
        }

        private static string TextoUsuario()
        {
            Empleado empleado = SesionActual.Empleado;
            if (empleado == null) return "Sesión no disponible";
            string perfil = SesionActual.EsAdministrador ? "Administrador" : empleado.Cargo?.NombreCargo + " · Personal del taller";
            return empleado.NombreCompleto + " · " + perfil;
        }

        private void CambiarMiClave()
        {
            try
            {
                SesionActual.VerificarEmpleado();
                using (var dialogo = new FrmEmpleados.DialogoNuevaClave(true))
                {
                    if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                    var servicio = new EmpleadoService(new EmpleadoRepository(), new CargoRepository());
                    string mensaje = servicio.CambiarMiClave(dialogo.ClaveActual, dialogo.Clave);
                    MessageBox.Show(this, mensaje, "Cambiar mi contraseña", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Cambiar mi contraseña", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void btnProveedoresMenu_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnProveedoresMenu);
            AbrirModulo(() => new FrmProveedores(), administrativo: true);
        }

        private void btnMantenimientoMenu_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnMantenimientoMenu);
            AbrirModulo(() => new FrmMantenimiento());
        }

        private void btnCerrarSesionMenu_Click(object sender, EventArgs e)
        {
            DialogResult confirmar = MessageBox.Show(this, "¿Deseas cerrar la sesión actual?", "Cerrar sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;
            EventHandler handler = SolicitarCierreSesion;
            if (handler != null) handler(this, EventArgs.Empty);
            else Close();
        }

        // ==========================================
        // AGREGADO: EVENTOS DE INVENTARIO Y FACTURACION
        // ==========================================

        private void btnArticulosMenu_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnArticulosMenu);

            AbrirModulo(() => new FrmArticulos());
        }

        private void btnFacturacionMenu_Click(object sender, EventArgs e)
        {
            btnServicio_Click(sender, e);
        }

        private void btnEmpleadosMenu_Click(object sender, EventArgs e)
        {
            PintarBotonActivo(btnEmpleadosMenu);
            AbrirModulo(() => new FrmEmpleados(), administrativo: true);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
