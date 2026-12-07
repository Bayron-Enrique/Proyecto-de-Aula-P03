using System.Drawing;
using System.Windows.Forms;

namespace PRESENTACION
{
    partial class FrmLiquidacionEmpleado
    {
        private System.ComponentModel.IContainer components;
        private TableLayoutPanel raiz;
        private TableLayoutPanel cabecera;
        private FlowLayoutPanel acciones;
        private TabControl pestanas;
        private Panel desplazamiento;
        private TableLayoutPanel datosContrato;
        private TabPage tabContrato;
        private TabPage tabPeriodos;
        private TabPage tabPartidas;
        private TabPage tabResultado;
        private TabPage tabHistorial;
        private TextBox txtContrato;
        private ComboBox cmbRegimen;
        private DateTimePicker dtIngreso;
        private DateTimePicker dtRetiro;
        private ComboBox cmbTipo;
        private ComboBox cmbMotivo;
        private DateTimePicker dtVencimiento;
        private CheckBox chkEspecial;
        private TextBox txtSalario;
        private TextBox txtMinimo;
        private TextBox txtAuxilio;
        private TextBox txtBaseVacaciones;
        private TextBox txtBaseIndemnizacion;
        private TextBox txtSoporteBases;
        private TextBox txtDiasSalario;
        private TextBox txtAuxilioPendiente;
        private TextBox txtVacacionesDisfrutadas;
        private TextBox txtVacacionesCompensadas;
        private TextBox txtExcluidosVacaciones;
        private TextBox txtDiasVerificados;
        private TextBox txtSoporteDias;
        private TextBox txtDiasObra;
        private TextBox txtSoporteObra;
        private CheckBox chkVerificado;
        private CheckBox chkSalarioVariable;
        private CheckBox chkVencimientoVerificado;
        private TextBox txtSalarioVariablePendiente;
        private Button btnCalcular;
        private Button btnGuardar;
        private Button btnLimpiar;
        private Button btnHistorial;
        private Button btnCerrar;
        private Button btnPeriodos;
        private Button btnDetalle;
        private DataGridView gridPeriodos;
        private DataGridView gridPartidas;
        private DataGridView gridResultado;
        private DataGridView gridHistorial;
        private ComboBox cmbEmpleado;
        private Label lblEmpleado;
        private Label lblPeriodos;
        private Label lblPartidas;
        private Label lblTotales;
        private Label lblHistorial;
        private Label lblContrato0_0;
        private Label lblContrato1_0;
        private Label lblContrato0_2;
        private Label lblContrato1_2;
        private Label lblContrato0_4;
        private Label lblContrato1_4;
        private Label lblContrato0_6;
        private Label lblContrato0_8;
        private Label lblContrato1_8;
        private Label lblContrato0_10;
        private Label lblContrato1_10;
        private Label lblContrato0_12;
        private Label lblContrato1_12;
        private Label lblContrato0_14;
        private Label lblContrato1_14;
        private Label lblContrato0_16;
        private Label lblContrato1_16;
        private Label lblContrato0_18;
        private Label lblContrato1_18;
        private Label lblContrato0_20;
        private Label lblContrato1_20;
        private Label lblContrato0_22;
        private Label lblContrato1_24;
        private DataGridViewTextBoxColumn gridPeriodosColumna0;
        private DataGridViewTextBoxColumn gridPeriodosColumna1;
        private DataGridViewTextBoxColumn gridPeriodosColumna2;
        private DataGridViewTextBoxColumn gridPeriodosColumna3;
        private DataGridViewTextBoxColumn gridPeriodosColumna4;
        private DataGridViewTextBoxColumn gridPeriodosColumna5;
        private DataGridViewTextBoxColumn gridPeriodosColumna6;
        private DataGridViewTextBoxColumn gridPeriodosColumna7;
        private DataGridViewTextBoxColumn gridPeriodosColumna8;
        private DataGridViewTextBoxColumn gridPeriodosColumna9;
        private DataGridViewTextBoxColumn gridPeriodosColumna10;
        private DataGridViewTextBoxColumn gridPeriodosColumna11;
        private DataGridViewComboBoxColumn gridPartidasColumna0;
        private DataGridViewTextBoxColumn gridPartidasColumna1;
        private DataGridViewTextBoxColumn gridPartidasColumna2;
        private DataGridViewTextBoxColumn gridResultadoColumna0;
        private DataGridViewTextBoxColumn gridResultadoColumna1;
        private DataGridViewTextBoxColumn gridResultadoColumna2;
        private DataGridViewTextBoxColumn gridResultadoColumna3;
        private DataGridViewTextBoxColumn gridResultadoColumna4;
        private DataGridViewTextBoxColumn gridResultadoColumna5;
        private DataGridViewTextBoxColumn gridResultadoColumna6;
        private DataGridViewTextBoxColumn gridHistorialColumna0;
        private DataGridViewTextBoxColumn gridHistorialColumna1;
        private DataGridViewTextBoxColumn gridHistorialColumna2;
        private DataGridViewTextBoxColumn gridHistorialColumna3;
        private DataGridViewTextBoxColumn gridHistorialColumna4;
        private DataGridViewTextBoxColumn gridHistorialColumna5;
        private DataGridViewTextBoxColumn gridHistorialColumna6;
        private DataGridViewTextBoxColumn gridHistorialColumna7;
        private ErrorProvider errores;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errores = new System.Windows.Forms.ErrorProvider(this.components);
            this.raiz = new System.Windows.Forms.TableLayoutPanel();
            this.cabecera = new System.Windows.Forms.TableLayoutPanel();
            this.cmbEmpleado = new System.Windows.Forms.ComboBox();
            this.lblEmpleado = new System.Windows.Forms.Label();
            this.pestanas = new System.Windows.Forms.TabControl();
            this.tabContrato = new System.Windows.Forms.TabPage();
            this.desplazamiento = new System.Windows.Forms.Panel();
            this.datosContrato = new System.Windows.Forms.TableLayoutPanel();
            this.lblContrato0_0 = new System.Windows.Forms.Label();
            this.txtContrato = new System.Windows.Forms.TextBox();
            this.lblContrato1_0 = new System.Windows.Forms.Label();
            this.cmbRegimen = new System.Windows.Forms.ComboBox();
            this.lblContrato0_2 = new System.Windows.Forms.Label();
            this.dtIngreso = new System.Windows.Forms.DateTimePicker();
            this.lblContrato1_2 = new System.Windows.Forms.Label();
            this.dtRetiro = new System.Windows.Forms.DateTimePicker();
            this.lblContrato0_4 = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblContrato1_4 = new System.Windows.Forms.Label();
            this.cmbMotivo = new System.Windows.Forms.ComboBox();
            this.lblContrato0_6 = new System.Windows.Forms.Label();
            this.dtVencimiento = new System.Windows.Forms.DateTimePicker();
            this.chkEspecial = new System.Windows.Forms.CheckBox();
            this.lblContrato0_8 = new System.Windows.Forms.Label();
            this.txtSalario = new System.Windows.Forms.TextBox();
            this.lblContrato1_8 = new System.Windows.Forms.Label();
            this.txtMinimo = new System.Windows.Forms.TextBox();
            this.lblContrato0_10 = new System.Windows.Forms.Label();
            this.txtAuxilio = new System.Windows.Forms.TextBox();
            this.lblContrato1_10 = new System.Windows.Forms.Label();
            this.txtBaseVacaciones = new System.Windows.Forms.TextBox();
            this.lblContrato0_12 = new System.Windows.Forms.Label();
            this.txtBaseIndemnizacion = new System.Windows.Forms.TextBox();
            this.lblContrato1_12 = new System.Windows.Forms.Label();
            this.txtSoporteBases = new System.Windows.Forms.TextBox();
            this.lblContrato0_14 = new System.Windows.Forms.Label();
            this.txtDiasSalario = new System.Windows.Forms.TextBox();
            this.lblContrato1_14 = new System.Windows.Forms.Label();
            this.txtAuxilioPendiente = new System.Windows.Forms.TextBox();
            this.lblContrato0_16 = new System.Windows.Forms.Label();
            this.txtVacacionesDisfrutadas = new System.Windows.Forms.TextBox();
            this.lblContrato1_16 = new System.Windows.Forms.Label();
            this.txtVacacionesCompensadas = new System.Windows.Forms.TextBox();
            this.lblContrato0_18 = new System.Windows.Forms.Label();
            this.txtExcluidosVacaciones = new System.Windows.Forms.TextBox();
            this.lblContrato1_18 = new System.Windows.Forms.Label();
            this.txtDiasVerificados = new System.Windows.Forms.TextBox();
            this.lblContrato0_20 = new System.Windows.Forms.Label();
            this.txtSoporteDias = new System.Windows.Forms.TextBox();
            this.lblContrato1_20 = new System.Windows.Forms.Label();
            this.txtDiasObra = new System.Windows.Forms.TextBox();
            this.lblContrato0_22 = new System.Windows.Forms.Label();
            this.txtSoporteObra = new System.Windows.Forms.TextBox();
            this.chkVerificado = new System.Windows.Forms.CheckBox();
            this.chkSalarioVariable = new System.Windows.Forms.CheckBox();
            this.lblContrato1_24 = new System.Windows.Forms.Label();
            this.txtSalarioVariablePendiente = new System.Windows.Forms.TextBox();
            this.chkVencimientoVerificado = new System.Windows.Forms.CheckBox();
            this.tabPeriodos = new System.Windows.Forms.TabPage();
            this.gridPeriodos = new System.Windows.Forms.DataGridView();
            this.gridPeriodosColumna0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPeriodosColumna11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPeriodos = new System.Windows.Forms.Label();
            this.btnPeriodos = new System.Windows.Forms.Button();
            this.tabPartidas = new System.Windows.Forms.TabPage();
            this.gridPartidas = new System.Windows.Forms.DataGridView();
            this.gridPartidasColumna0 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.gridPartidasColumna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridPartidasColumna2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPartidas = new System.Windows.Forms.Label();
            this.tabResultado = new System.Windows.Forms.TabPage();
            this.gridResultado = new System.Windows.Forms.DataGridView();
            this.gridResultadoColumna0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridResultadoColumna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridResultadoColumna2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridResultadoColumna3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridResultadoColumna4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridResultadoColumna5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridResultadoColumna6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotales = new System.Windows.Forms.Label();
            this.tabHistorial = new System.Windows.Forms.TabPage();
            this.gridHistorial = new System.Windows.Forms.DataGridView();
            this.gridHistorialColumna0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHistorialColumna1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHistorialColumna2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHistorialColumna3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHistorialColumna4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHistorialColumna5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHistorialColumna6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridHistorialColumna7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.btnDetalle = new System.Windows.Forms.Button();
            this.acciones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnHistorial = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errores)).BeginInit();
            this.raiz.SuspendLayout();
            this.cabecera.SuspendLayout();
            this.pestanas.SuspendLayout();
            this.tabContrato.SuspendLayout();
            this.desplazamiento.SuspendLayout();
            this.datosContrato.SuspendLayout();
            this.tabPeriodos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPeriodos)).BeginInit();
            this.tabPartidas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPartidas)).BeginInit();
            this.tabResultado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResultado)).BeginInit();
            this.tabHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistorial)).BeginInit();
            this.acciones.SuspendLayout();
            this.SuspendLayout();
            // 
            // errores
            // 
            this.errores.ContainerControl = this;
            // 
            // raiz
            // 
            this.raiz.ColumnCount = 1;
            this.raiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.raiz.Controls.Add(this.cabecera, 0, 0);
            this.raiz.Controls.Add(this.pestanas, 0, 1);
            this.raiz.Controls.Add(this.acciones, 0, 2);
            this.raiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.raiz.Location = new System.Drawing.Point(0, 0);
            this.raiz.Name = "raiz";
            this.raiz.Padding = new System.Windows.Forms.Padding(12);
            this.raiz.RowCount = 3;
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.raiz.Size = new System.Drawing.Size(1080, 710);
            this.raiz.TabIndex = 0;
            // 
            // cabecera
            // 
            this.cabecera.ColumnCount = 1;
            this.cabecera.Controls.Add(this.cmbEmpleado, 0, 0);
            this.cabecera.Controls.Add(this.lblEmpleado, 0, 1);
            this.cabecera.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cabecera.Location = new System.Drawing.Point(15, 15);
            this.cabecera.Name = "cabecera";
            this.cabecera.RowCount = 2;
            this.cabecera.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.cabecera.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.cabecera.Size = new System.Drawing.Size(1050, 64);
            this.cabecera.TabIndex = 0;
            // 
            // cmbEmpleado
            // 
            this.cmbEmpleado.AccessibleName = "Buscar o seleccionar empleado";
            this.cmbEmpleado.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmpleado.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbEmpleado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmpleado.Location = new System.Drawing.Point(3, 3);
            this.cmbEmpleado.Name = "cmbEmpleado";
            this.cmbEmpleado.Size = new System.Drawing.Size(1044, 28);
            this.cmbEmpleado.TabIndex = 0;
            // 
            // lblEmpleado
            // 
            this.lblEmpleado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmpleado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmpleado.Location = new System.Drawing.Point(3, 32);
            this.lblEmpleado.Name = "lblEmpleado";
            this.lblEmpleado.Size = new System.Drawing.Size(1044, 32);
            this.lblEmpleado.TabIndex = 1;
            this.lblEmpleado.Text = "Selecciona un empleado por cédula o nombre.";
            this.lblEmpleado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pestanas
            // 
            this.pestanas.Controls.Add(this.tabContrato);
            this.pestanas.Controls.Add(this.tabPeriodos);
            this.pestanas.Controls.Add(this.tabPartidas);
            this.pestanas.Controls.Add(this.tabResultado);
            this.pestanas.Controls.Add(this.tabHistorial);
            this.pestanas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pestanas.Location = new System.Drawing.Point(15, 85);
            this.pestanas.Name = "pestanas";
            this.pestanas.SelectedIndex = 0;
            this.pestanas.Size = new System.Drawing.Size(1050, 560);
            this.pestanas.TabIndex = 1;
            // 
            // tabContrato
            // 
            this.tabContrato.BackColor = System.Drawing.Color.White;
            this.tabContrato.Controls.Add(this.desplazamiento);
            this.tabContrato.Location = new System.Drawing.Point(4, 29);
            this.tabContrato.Name = "tabContrato";
            this.tabContrato.Padding = new System.Windows.Forms.Padding(8);
            this.tabContrato.Size = new System.Drawing.Size(1042, 527);
            this.tabContrato.TabIndex = 0;
            this.tabContrato.Text = "Contrato y salarios";
            // 
            // desplazamiento
            // 
            this.desplazamiento.AutoScroll = true;
            this.desplazamiento.Controls.Add(this.datosContrato);
            this.desplazamiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.desplazamiento.Location = new System.Drawing.Point(8, 8);
            this.desplazamiento.Name = "desplazamiento";
            this.desplazamiento.Size = new System.Drawing.Size(1026, 511);
            this.desplazamiento.TabIndex = 0;
            // 
            // datosContrato
            // 
            this.datosContrato.AutoSize = true;
            this.datosContrato.ColumnCount = 2;
            this.datosContrato.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.datosContrato.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.datosContrato.Controls.Add(this.lblContrato0_0, 0, 0);
            this.datosContrato.Controls.Add(this.txtContrato, 0, 1);
            this.datosContrato.Controls.Add(this.lblContrato1_0, 1, 0);
            this.datosContrato.Controls.Add(this.cmbRegimen, 1, 1);
            this.datosContrato.Controls.Add(this.lblContrato0_2, 0, 2);
            this.datosContrato.Controls.Add(this.dtIngreso, 0, 3);
            this.datosContrato.Controls.Add(this.lblContrato1_2, 1, 2);
            this.datosContrato.Controls.Add(this.dtRetiro, 1, 3);
            this.datosContrato.Controls.Add(this.lblContrato0_4, 0, 4);
            this.datosContrato.Controls.Add(this.cmbTipo, 0, 5);
            this.datosContrato.Controls.Add(this.lblContrato1_4, 1, 4);
            this.datosContrato.Controls.Add(this.cmbMotivo, 1, 5);
            this.datosContrato.Controls.Add(this.lblContrato0_6, 0, 6);
            this.datosContrato.Controls.Add(this.dtVencimiento, 0, 7);
            this.datosContrato.Controls.Add(this.chkEspecial, 1, 7);
            this.datosContrato.Controls.Add(this.lblContrato0_8, 0, 8);
            this.datosContrato.Controls.Add(this.txtSalario, 0, 9);
            this.datosContrato.Controls.Add(this.lblContrato1_8, 1, 8);
            this.datosContrato.Controls.Add(this.txtMinimo, 1, 9);
            this.datosContrato.Controls.Add(this.lblContrato0_10, 0, 10);
            this.datosContrato.Controls.Add(this.txtAuxilio, 0, 11);
            this.datosContrato.Controls.Add(this.lblContrato1_10, 1, 10);
            this.datosContrato.Controls.Add(this.txtBaseVacaciones, 1, 11);
            this.datosContrato.Controls.Add(this.lblContrato0_12, 0, 12);
            this.datosContrato.Controls.Add(this.txtBaseIndemnizacion, 0, 13);
            this.datosContrato.Controls.Add(this.lblContrato1_12, 1, 12);
            this.datosContrato.Controls.Add(this.txtSoporteBases, 1, 13);
            this.datosContrato.Controls.Add(this.lblContrato0_14, 0, 14);
            this.datosContrato.Controls.Add(this.txtDiasSalario, 0, 15);
            this.datosContrato.Controls.Add(this.lblContrato1_14, 1, 14);
            this.datosContrato.Controls.Add(this.txtAuxilioPendiente, 1, 15);
            this.datosContrato.Controls.Add(this.lblContrato0_16, 0, 16);
            this.datosContrato.Controls.Add(this.txtVacacionesDisfrutadas, 0, 17);
            this.datosContrato.Controls.Add(this.lblContrato1_16, 1, 16);
            this.datosContrato.Controls.Add(this.txtVacacionesCompensadas, 1, 17);
            this.datosContrato.Controls.Add(this.lblContrato0_18, 0, 18);
            this.datosContrato.Controls.Add(this.txtExcluidosVacaciones, 0, 19);
            this.datosContrato.Controls.Add(this.lblContrato1_18, 1, 18);
            this.datosContrato.Controls.Add(this.txtDiasVerificados, 1, 19);
            this.datosContrato.Controls.Add(this.lblContrato0_20, 0, 20);
            this.datosContrato.Controls.Add(this.txtSoporteDias, 0, 21);
            this.datosContrato.Controls.Add(this.lblContrato1_20, 1, 20);
            this.datosContrato.Controls.Add(this.txtDiasObra, 1, 21);
            this.datosContrato.Controls.Add(this.lblContrato0_22, 0, 22);
            this.datosContrato.Controls.Add(this.txtSoporteObra, 0, 23);
            this.datosContrato.Controls.Add(this.chkVerificado, 1, 23);
            this.datosContrato.Controls.Add(this.chkSalarioVariable, 0, 25);
            this.datosContrato.Controls.Add(this.lblContrato1_24, 1, 24);
            this.datosContrato.Controls.Add(this.txtSalarioVariablePendiente, 1, 25);
            this.datosContrato.Controls.Add(this.chkVencimientoVerificado, 0, 26);
            this.datosContrato.Dock = System.Windows.Forms.DockStyle.Top;
            this.datosContrato.Location = new System.Drawing.Point(0, 0);
            this.datosContrato.Name = "datosContrato";
            this.datosContrato.Padding = new System.Windows.Forms.Padding(10);
            this.datosContrato.RowCount = 27;
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.datosContrato.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.datosContrato.Size = new System.Drawing.Size(1005, 758);
            this.datosContrato.TabIndex = 0;
            // 
            // lblContrato0_0
            // 
            this.lblContrato0_0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_0.Location = new System.Drawing.Point(13, 10);
            this.lblContrato0_0.Name = "lblContrato0_0";
            this.lblContrato0_0.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_0.TabIndex = 0;
            this.lblContrato0_0.Text = "Identificador del contrato";
            this.lblContrato0_0.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtContrato
            // 
            this.txtContrato.AccessibleName = "Identificador del contrato";
            this.txtContrato.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtContrato.Location = new System.Drawing.Point(13, 35);
            this.txtContrato.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtContrato.MaxLength = 60;
            this.txtContrato.Name = "txtContrato";
            this.txtContrato.Size = new System.Drawing.Size(475, 27);
            this.txtContrato.TabIndex = 1;
            // 
            // lblContrato1_0
            // 
            this.lblContrato1_0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_0.Location = new System.Drawing.Point(505, 10);
            this.lblContrato1_0.Name = "lblContrato1_0";
            this.lblContrato1_0.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_0.TabIndex = 2;
            this.lblContrato1_0.Text = "Régimen laboral";
            this.lblContrato1_0.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbRegimen
            // 
            this.cmbRegimen.AccessibleName = "Régimen laboral";
            this.cmbRegimen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbRegimen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegimen.Location = new System.Drawing.Point(505, 35);
            this.cmbRegimen.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.cmbRegimen.Name = "cmbRegimen";
            this.cmbRegimen.Size = new System.Drawing.Size(476, 28);
            this.cmbRegimen.TabIndex = 3;
            // 
            // lblContrato0_2
            // 
            this.lblContrato0_2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_2.Location = new System.Drawing.Point(13, 64);
            this.lblContrato0_2.Name = "lblContrato0_2";
            this.lblContrato0_2.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_2.TabIndex = 4;
            this.lblContrato0_2.Text = "Fecha de ingreso";
            this.lblContrato0_2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dtIngreso
            // 
            this.dtIngreso.AccessibleName = "Fecha de ingreso";
            this.dtIngreso.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtIngreso.Location = new System.Drawing.Point(13, 89);
            this.dtIngreso.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.dtIngreso.Name = "dtIngreso";
            this.dtIngreso.Size = new System.Drawing.Size(475, 27);
            this.dtIngreso.TabIndex = 5;
            // 
            // lblContrato1_2
            // 
            this.lblContrato1_2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_2.Location = new System.Drawing.Point(505, 64);
            this.lblContrato1_2.Name = "lblContrato1_2";
            this.lblContrato1_2.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_2.TabIndex = 6;
            this.lblContrato1_2.Text = "Fecha de retiro";
            this.lblContrato1_2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dtRetiro
            // 
            this.dtRetiro.AccessibleName = "Fecha de retiro";
            this.dtRetiro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtRetiro.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtRetiro.Location = new System.Drawing.Point(505, 89);
            this.dtRetiro.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.dtRetiro.Name = "dtRetiro";
            this.dtRetiro.Size = new System.Drawing.Size(476, 27);
            this.dtRetiro.TabIndex = 7;
            // 
            // lblContrato0_4
            // 
            this.lblContrato0_4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_4.Location = new System.Drawing.Point(13, 118);
            this.lblContrato0_4.Name = "lblContrato0_4";
            this.lblContrato0_4.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_4.TabIndex = 8;
            this.lblContrato0_4.Text = "Tipo de contrato";
            this.lblContrato0_4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbTipo
            // 
            this.cmbTipo.AccessibleName = "Tipo de contrato";
            this.cmbTipo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Location = new System.Drawing.Point(13, 143);
            this.cmbTipo.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(475, 28);
            this.cmbTipo.TabIndex = 9;
            // 
            // lblContrato1_4
            // 
            this.lblContrato1_4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_4.Location = new System.Drawing.Point(505, 118);
            this.lblContrato1_4.Name = "lblContrato1_4";
            this.lblContrato1_4.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_4.TabIndex = 10;
            this.lblContrato1_4.Text = "Motivo de terminación";
            this.lblContrato1_4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmbMotivo
            // 
            this.cmbMotivo.AccessibleName = "Motivo de terminación";
            this.cmbMotivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbMotivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMotivo.Location = new System.Drawing.Point(505, 143);
            this.cmbMotivo.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.cmbMotivo.Name = "cmbMotivo";
            this.cmbMotivo.Size = new System.Drawing.Size(476, 28);
            this.cmbMotivo.TabIndex = 11;
            // 
            // lblContrato0_6
            // 
            this.lblContrato0_6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_6.Location = new System.Drawing.Point(13, 172);
            this.lblContrato0_6.Name = "lblContrato0_6";
            this.lblContrato0_6.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_6.TabIndex = 12;
            this.lblContrato0_6.Text = "Vencimiento pactado";
            this.lblContrato0_6.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // dtVencimiento
            // 
            this.dtVencimiento.AccessibleName = "Vencimiento pactado";
            this.dtVencimiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtVencimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVencimiento.Location = new System.Drawing.Point(13, 197);
            this.dtVencimiento.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.dtVencimiento.Name = "dtVencimiento";
            this.dtVencimiento.Size = new System.Drawing.Size(475, 27);
            this.dtVencimiento.TabIndex = 13;
            // 
            // chkEspecial
            // 
            this.chkEspecial.AccessibleName = "Circunstancia que requiere revisión jurídica";
            this.chkEspecial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkEspecial.Location = new System.Drawing.Point(505, 197);
            this.chkEspecial.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.chkEspecial.Name = "chkEspecial";
            this.chkEspecial.Size = new System.Drawing.Size(476, 26);
            this.chkEspecial.TabIndex = 14;
            this.chkEspecial.Text = "Circunstancia que requiere revisión jurídica";
            // 
            // lblContrato0_8
            // 
            this.lblContrato0_8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_8.Location = new System.Drawing.Point(13, 226);
            this.lblContrato0_8.Name = "lblContrato0_8";
            this.lblContrato0_8.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_8.TabIndex = 15;
            this.lblContrato0_8.Text = "Salario básico mensual";
            this.lblContrato0_8.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtSalario
            // 
            this.txtSalario.AccessibleName = "Salario básico mensual";
            this.txtSalario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSalario.Location = new System.Drawing.Point(13, 251);
            this.txtSalario.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtSalario.MaxLength = 22;
            this.txtSalario.Name = "txtSalario";
            this.txtSalario.Size = new System.Drawing.Size(475, 27);
            this.txtSalario.TabIndex = 16;
            // 
            // lblContrato1_8
            // 
            this.lblContrato1_8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_8.Location = new System.Drawing.Point(505, 226);
            this.lblContrato1_8.Name = "lblContrato1_8";
            this.lblContrato1_8.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_8.TabIndex = 17;
            this.lblContrato1_8.Text = "SMMLV aplicable al retiro";
            this.lblContrato1_8.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtMinimo
            // 
            this.txtMinimo.AccessibleName = "SMMLV aplicable al retiro";
            this.txtMinimo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMinimo.Location = new System.Drawing.Point(505, 251);
            this.txtMinimo.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtMinimo.MaxLength = 22;
            this.txtMinimo.Name = "txtMinimo";
            this.txtMinimo.Size = new System.Drawing.Size(476, 27);
            this.txtMinimo.TabIndex = 18;
            // 
            // lblContrato0_10
            // 
            this.lblContrato0_10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_10.Location = new System.Drawing.Point(13, 280);
            this.lblContrato0_10.Name = "lblContrato0_10";
            this.lblContrato0_10.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_10.TabIndex = 19;
            this.lblContrato0_10.Text = "Auxilio mensual al retiro (referencia)";
            this.lblContrato0_10.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtAuxilio
            // 
            this.txtAuxilio.AccessibleName = "Auxilio mensual al retiro (referencia)";
            this.txtAuxilio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAuxilio.Location = new System.Drawing.Point(13, 305);
            this.txtAuxilio.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtAuxilio.MaxLength = 22;
            this.txtAuxilio.Name = "txtAuxilio";
            this.txtAuxilio.Size = new System.Drawing.Size(475, 27);
            this.txtAuxilio.TabIndex = 20;
            // 
            // lblContrato1_10
            // 
            this.lblContrato1_10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_10.Location = new System.Drawing.Point(505, 280);
            this.lblContrato1_10.Name = "lblContrato1_10";
            this.lblContrato1_10.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_10.TabIndex = 21;
            this.lblContrato1_10.Text = "Base mensual de vacaciones (sin auxilio)";
            this.lblContrato1_10.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtBaseVacaciones
            // 
            this.txtBaseVacaciones.AccessibleName = "Base mensual de vacaciones (sin auxilio)";
            this.txtBaseVacaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBaseVacaciones.Location = new System.Drawing.Point(505, 305);
            this.txtBaseVacaciones.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtBaseVacaciones.MaxLength = 22;
            this.txtBaseVacaciones.Name = "txtBaseVacaciones";
            this.txtBaseVacaciones.Size = new System.Drawing.Size(476, 27);
            this.txtBaseVacaciones.TabIndex = 22;
            // 
            // lblContrato0_12
            // 
            this.lblContrato0_12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_12.Location = new System.Drawing.Point(13, 334);
            this.lblContrato0_12.Name = "lblContrato0_12";
            this.lblContrato0_12.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_12.TabIndex = 23;
            this.lblContrato0_12.Text = "Base mensual de indemnización (sin auxilio)";
            this.lblContrato0_12.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtBaseIndemnizacion
            // 
            this.txtBaseIndemnizacion.AccessibleName = "Base mensual de indemnización (sin auxilio)";
            this.txtBaseIndemnizacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBaseIndemnizacion.Location = new System.Drawing.Point(13, 359);
            this.txtBaseIndemnizacion.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtBaseIndemnizacion.MaxLength = 22;
            this.txtBaseIndemnizacion.Name = "txtBaseIndemnizacion";
            this.txtBaseIndemnizacion.Size = new System.Drawing.Size(475, 27);
            this.txtBaseIndemnizacion.TabIndex = 24;
            // 
            // lblContrato1_12
            // 
            this.lblContrato1_12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_12.Location = new System.Drawing.Point(505, 334);
            this.lblContrato1_12.Name = "lblContrato1_12";
            this.lblContrato1_12.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_12.TabIndex = 25;
            this.lblContrato1_12.Text = "Soporte de las bases y los saldos";
            this.lblContrato1_12.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtSoporteBases
            // 
            this.txtSoporteBases.AccessibleName = "Soporte de las bases y los saldos";
            this.txtSoporteBases.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoporteBases.Location = new System.Drawing.Point(505, 359);
            this.txtSoporteBases.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtSoporteBases.MaxLength = 500;
            this.txtSoporteBases.Name = "txtSoporteBases";
            this.txtSoporteBases.Size = new System.Drawing.Size(476, 27);
            this.txtSoporteBases.TabIndex = 26;
            // 
            // lblContrato0_14
            // 
            this.lblContrato0_14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_14.Location = new System.Drawing.Point(13, 388);
            this.lblContrato0_14.Name = "lblContrato0_14";
            this.lblContrato0_14.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_14.TabIndex = 27;
            this.lblContrato0_14.Text = "Días de salario básico pendientes";
            this.lblContrato0_14.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtDiasSalario
            // 
            this.txtDiasSalario.AccessibleName = "Días de salario básico pendientes";
            this.txtDiasSalario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiasSalario.Location = new System.Drawing.Point(13, 413);
            this.txtDiasSalario.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtDiasSalario.MaxLength = 6;
            this.txtDiasSalario.Name = "txtDiasSalario";
            this.txtDiasSalario.Size = new System.Drawing.Size(475, 27);
            this.txtDiasSalario.TabIndex = 28;
            // 
            // lblContrato1_14
            // 
            this.lblContrato1_14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_14.Location = new System.Drawing.Point(505, 388);
            this.lblContrato1_14.Name = "lblContrato1_14";
            this.lblContrato1_14.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_14.TabIndex = 29;
            this.lblContrato1_14.Text = "Auxilio de transporte pendiente en pesos";
            this.lblContrato1_14.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtAuxilioPendiente
            // 
            this.txtAuxilioPendiente.AccessibleName = "Auxilio de transporte pendiente en pesos";
            this.txtAuxilioPendiente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAuxilioPendiente.Location = new System.Drawing.Point(505, 413);
            this.txtAuxilioPendiente.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtAuxilioPendiente.MaxLength = 22;
            this.txtAuxilioPendiente.Name = "txtAuxilioPendiente";
            this.txtAuxilioPendiente.Size = new System.Drawing.Size(476, 27);
            this.txtAuxilioPendiente.TabIndex = 30;
            // 
            // lblContrato0_16
            // 
            this.lblContrato0_16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_16.Location = new System.Drawing.Point(13, 442);
            this.lblContrato0_16.Name = "lblContrato0_16";
            this.lblContrato0_16.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_16.TabIndex = 31;
            this.lblContrato0_16.Text = "Días de vacaciones disfrutados";
            this.lblContrato0_16.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtVacacionesDisfrutadas
            // 
            this.txtVacacionesDisfrutadas.AccessibleName = "Días de vacaciones disfrutados";
            this.txtVacacionesDisfrutadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVacacionesDisfrutadas.Location = new System.Drawing.Point(13, 467);
            this.txtVacacionesDisfrutadas.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtVacacionesDisfrutadas.MaxLength = 18;
            this.txtVacacionesDisfrutadas.Name = "txtVacacionesDisfrutadas";
            this.txtVacacionesDisfrutadas.Size = new System.Drawing.Size(475, 27);
            this.txtVacacionesDisfrutadas.TabIndex = 32;
            // 
            // lblContrato1_16
            // 
            this.lblContrato1_16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_16.Location = new System.Drawing.Point(505, 442);
            this.lblContrato1_16.Name = "lblContrato1_16";
            this.lblContrato1_16.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_16.TabIndex = 33;
            this.lblContrato1_16.Text = "Días de vacaciones compensados";
            this.lblContrato1_16.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtVacacionesCompensadas
            // 
            this.txtVacacionesCompensadas.AccessibleName = "Días de vacaciones compensados";
            this.txtVacacionesCompensadas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVacacionesCompensadas.Location = new System.Drawing.Point(505, 467);
            this.txtVacacionesCompensadas.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtVacacionesCompensadas.MaxLength = 18;
            this.txtVacacionesCompensadas.Name = "txtVacacionesCompensadas";
            this.txtVacacionesCompensadas.Size = new System.Drawing.Size(476, 27);
            this.txtVacacionesCompensadas.TabIndex = 34;
            // 
            // lblContrato0_18
            // 
            this.lblContrato0_18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_18.Location = new System.Drawing.Point(13, 496);
            this.lblContrato0_18.Name = "lblContrato0_18";
            this.lblContrato0_18.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_18.TabIndex = 35;
            this.lblContrato0_18.Text = "Días excluidos de vacaciones";
            this.lblContrato0_18.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtExcluidosVacaciones
            // 
            this.txtExcluidosVacaciones.AccessibleName = "Días excluidos de vacaciones";
            this.txtExcluidosVacaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtExcluidosVacaciones.Location = new System.Drawing.Point(13, 521);
            this.txtExcluidosVacaciones.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtExcluidosVacaciones.MaxLength = 6;
            this.txtExcluidosVacaciones.Name = "txtExcluidosVacaciones";
            this.txtExcluidosVacaciones.Size = new System.Drawing.Size(475, 27);
            this.txtExcluidosVacaciones.TabIndex = 36;
            // 
            // lblContrato1_18
            // 
            this.lblContrato1_18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_18.Location = new System.Drawing.Point(505, 496);
            this.lblContrato1_18.Name = "lblContrato1_18";
            this.lblContrato1_18.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_18.TabIndex = 37;
            this.lblContrato1_18.Text = "Días de servicio verificados (opcional)";
            this.lblContrato1_18.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtDiasVerificados
            // 
            this.txtDiasVerificados.AccessibleName = "Días de servicio verificados (opcional)";
            this.txtDiasVerificados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiasVerificados.Location = new System.Drawing.Point(505, 521);
            this.txtDiasVerificados.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtDiasVerificados.MaxLength = 6;
            this.txtDiasVerificados.Name = "txtDiasVerificados";
            this.txtDiasVerificados.Size = new System.Drawing.Size(476, 27);
            this.txtDiasVerificados.TabIndex = 38;
            // 
            // lblContrato0_20
            // 
            this.lblContrato0_20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_20.Location = new System.Drawing.Point(13, 550);
            this.lblContrato0_20.Name = "lblContrato0_20";
            this.lblContrato0_20.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_20.TabIndex = 39;
            this.lblContrato0_20.Text = "Soporte de días verificados o excluidos";
            this.lblContrato0_20.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtSoporteDias
            // 
            this.txtSoporteDias.AccessibleName = "Soporte de días verificados o excluidos";
            this.txtSoporteDias.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoporteDias.Location = new System.Drawing.Point(13, 575);
            this.txtSoporteDias.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtSoporteDias.MaxLength = 500;
            this.txtSoporteDias.Name = "txtSoporteDias";
            this.txtSoporteDias.Size = new System.Drawing.Size(475, 27);
            this.txtSoporteDias.TabIndex = 40;
            // 
            // lblContrato1_20
            // 
            this.lblContrato1_20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_20.Location = new System.Drawing.Point(505, 550);
            this.lblContrato1_20.Name = "lblContrato1_20";
            this.lblContrato1_20.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_20.TabIndex = 41;
            this.lblContrato1_20.Text = "Días restantes estimados de la obra";
            this.lblContrato1_20.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtDiasObra
            // 
            this.txtDiasObra.AccessibleName = "Días restantes estimados de la obra";
            this.txtDiasObra.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiasObra.Location = new System.Drawing.Point(505, 575);
            this.txtDiasObra.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtDiasObra.MaxLength = 6;
            this.txtDiasObra.Name = "txtDiasObra";
            this.txtDiasObra.Size = new System.Drawing.Size(476, 27);
            this.txtDiasObra.TabIndex = 42;
            // 
            // lblContrato0_22
            // 
            this.lblContrato0_22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato0_22.Location = new System.Drawing.Point(13, 604);
            this.lblContrato0_22.Name = "lblContrato0_22";
            this.lblContrato0_22.Size = new System.Drawing.Size(486, 22);
            this.lblContrato0_22.TabIndex = 43;
            this.lblContrato0_22.Text = "Justificación de los días restantes de obra";
            this.lblContrato0_22.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtSoporteObra
            // 
            this.txtSoporteObra.AccessibleName = "Justificación de los días restantes de obra";
            this.txtSoporteObra.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoporteObra.Location = new System.Drawing.Point(13, 629);
            this.txtSoporteObra.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtSoporteObra.MaxLength = 500;
            this.txtSoporteObra.Name = "txtSoporteObra";
            this.txtSoporteObra.Size = new System.Drawing.Size(475, 27);
            this.txtSoporteObra.TabIndex = 44;
            // 
            // chkVerificado
            // 
            this.chkVerificado.AccessibleName = "Confirmo que revisé las bases, pagos y saldos";
            this.chkVerificado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkVerificado.Location = new System.Drawing.Point(505, 629);
            this.chkVerificado.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.chkVerificado.Name = "chkVerificado";
            this.chkVerificado.Size = new System.Drawing.Size(476, 26);
            this.chkVerificado.TabIndex = 45;
            this.chkVerificado.Text = "Confirmo que revisé las bases, pagos y saldos";
            // 
            // chkSalarioVariable
            // 
            this.chkSalarioVariable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkSalarioVariable.Location = new System.Drawing.Point(13, 683);
            this.chkSalarioVariable.Name = "chkSalarioVariable";
            this.chkSalarioVariable.Size = new System.Drawing.Size(486, 26);
            this.chkSalarioVariable.TabIndex = 46;
            this.chkSalarioVariable.Text = "Salario variable o mixto";
            // 
            // lblContrato1_24
            // 
            this.lblContrato1_24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblContrato1_24.Location = new System.Drawing.Point(505, 658);
            this.lblContrato1_24.Name = "lblContrato1_24";
            this.lblContrato1_24.Size = new System.Drawing.Size(487, 22);
            this.lblContrato1_24.TabIndex = 47;
            this.lblContrato1_24.Text = "Saldo salarial variable verificado (sin las partidas separadas)";
            this.lblContrato1_24.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txtSalarioVariablePendiente
            // 
            this.txtSalarioVariablePendiente.AccessibleName = "Saldo salarial variable verificado";
            this.txtSalarioVariablePendiente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSalarioVariablePendiente.Location = new System.Drawing.Point(505, 683);
            this.txtSalarioVariablePendiente.Margin = new System.Windows.Forms.Padding(3, 3, 14, 3);
            this.txtSalarioVariablePendiente.MaxLength = 22;
            this.txtSalarioVariablePendiente.Name = "txtSalarioVariablePendiente";
            this.txtSalarioVariablePendiente.Size = new System.Drawing.Size(476, 27);
            this.txtSalarioVariablePendiente.TabIndex = 48;
            // 
            // chkVencimientoVerificado
            // 
            this.datosContrato.SetColumnSpan(this.chkVencimientoVerificado, 2);
            this.chkVencimientoVerificado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkVencimientoVerificado.Location = new System.Drawing.Point(13, 715);
            this.chkVencimientoVerificado.Name = "chkVencimientoVerificado";
            this.chkVencimientoVerificado.Size = new System.Drawing.Size(979, 30);
            this.chkVencimientoVerificado.TabIndex = 49;
            this.chkVencimientoVerificado.Text = "Verifiqué el preaviso aplicable y las posibles prórrogas";
            // 
            // tabPeriodos
            // 
            this.tabPeriodos.BackColor = System.Drawing.Color.White;
            this.tabPeriodos.Controls.Add(this.gridPeriodos);
            this.tabPeriodos.Controls.Add(this.lblPeriodos);
            this.tabPeriodos.Controls.Add(this.btnPeriodos);
            this.tabPeriodos.Location = new System.Drawing.Point(4, 29);
            this.tabPeriodos.Name = "tabPeriodos";
            this.tabPeriodos.Padding = new System.Windows.Forms.Padding(8);
            this.tabPeriodos.Size = new System.Drawing.Size(1042, 527);
            this.tabPeriodos.TabIndex = 1;
            this.tabPeriodos.Text = "Prestaciones por período";
            // 
            // gridPeriodos
            // 
            this.gridPeriodos.AllowUserToAddRows = false;
            this.gridPeriodos.AllowUserToDeleteRows = false;
            this.gridPeriodos.BackgroundColor = System.Drawing.Color.White;
            this.gridPeriodos.ColumnHeadersHeight = 29;
            this.gridPeriodos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridPeriodosColumna0,
            this.gridPeriodosColumna1,
            this.gridPeriodosColumna2,
            this.gridPeriodosColumna3,
            this.gridPeriodosColumna4,
            this.gridPeriodosColumna5,
            this.gridPeriodosColumna6,
            this.gridPeriodosColumna7,
            this.gridPeriodosColumna8,
            this.gridPeriodosColumna9,
            this.gridPeriodosColumna10,
            this.gridPeriodosColumna11});
            this.gridPeriodos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPeriodos.Location = new System.Drawing.Point(8, 73);
            this.gridPeriodos.MultiSelect = false;
            this.gridPeriodos.Name = "gridPeriodos";
            this.gridPeriodos.RowHeadersVisible = false;
            this.gridPeriodos.RowHeadersWidth = 51;
            this.gridPeriodos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridPeriodos.Size = new System.Drawing.Size(1026, 414);
            this.gridPeriodos.TabIndex = 0;
            // 
            // gridPeriodosColumna0
            // 
            this.gridPeriodosColumna0.HeaderText = "Prestación";
            this.gridPeriodosColumna0.MinimumWidth = 6;
            this.gridPeriodosColumna0.Name = "gridPeriodosColumna0";
            this.gridPeriodosColumna0.ReadOnly = true;
            this.gridPeriodosColumna0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna0.Width = 105;
            // 
            // gridPeriodosColumna1
            // 
            this.gridPeriodosColumna1.HeaderText = "Desde";
            this.gridPeriodosColumna1.MinimumWidth = 6;
            this.gridPeriodosColumna1.Name = "gridPeriodosColumna1";
            this.gridPeriodosColumna1.ReadOnly = true;
            this.gridPeriodosColumna1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna1.Width = 82;
            // 
            // gridPeriodosColumna2
            // 
            this.gridPeriodosColumna2.HeaderText = "Hasta";
            this.gridPeriodosColumna2.MinimumWidth = 6;
            this.gridPeriodosColumna2.Name = "gridPeriodosColumna2";
            this.gridPeriodosColumna2.ReadOnly = true;
            this.gridPeriodosColumna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna2.Width = 82;
            // 
            // gridPeriodosColumna3
            // 
            this.gridPeriodosColumna3.HeaderText = "Días del período";
            this.gridPeriodosColumna3.MinimumWidth = 6;
            this.gridPeriodosColumna3.Name = "gridPeriodosColumna3";
            this.gridPeriodosColumna3.ReadOnly = true;
            this.gridPeriodosColumna3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna3.Width = 88;
            // 
            // gridPeriodosColumna4
            // 
            this.gridPeriodosColumna4.HeaderText = "Base salarial";
            this.gridPeriodosColumna4.MinimumWidth = 6;
            this.gridPeriodosColumna4.Name = "gridPeriodosColumna4";
            this.gridPeriodosColumna4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna4.Width = 97;
            // 
            // gridPeriodosColumna5
            // 
            this.gridPeriodosColumna5.HeaderText = "Auxilio base";
            this.gridPeriodosColumna5.MinimumWidth = 6;
            this.gridPeriodosColumna5.Name = "gridPeriodosColumna5";
            this.gridPeriodosColumna5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna5.Width = 91;
            // 
            // gridPeriodosColumna6
            // 
            this.gridPeriodosColumna6.HeaderText = "Días excluidos";
            this.gridPeriodosColumna6.MinimumWidth = 6;
            this.gridPeriodosColumna6.Name = "gridPeriodosColumna6";
            this.gridPeriodosColumna6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna6.Width = 94;
            // 
            // gridPeriodosColumna7
            // 
            this.gridPeriodosColumna7.HeaderText = "Días verificados";
            this.gridPeriodosColumna7.MinimumWidth = 6;
            this.gridPeriodosColumna7.Name = "gridPeriodosColumna7";
            this.gridPeriodosColumna7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna7.Width = 125;
            // 
            // gridPeriodosColumna8
            // 
            this.gridPeriodosColumna8.HeaderText = "Pago previo";
            this.gridPeriodosColumna8.MinimumWidth = 6;
            this.gridPeriodosColumna8.Name = "gridPeriodosColumna8";
            this.gridPeriodosColumna8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna8.Width = 93;
            // 
            // gridPeriodosColumna9
            // 
            this.gridPeriodosColumna9.HeaderText = "Intereses pagados";
            this.gridPeriodosColumna9.MinimumWidth = 6;
            this.gridPeriodosColumna9.Name = "gridPeriodosColumna9";
            this.gridPeriodosColumna9.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna9.Width = 107;
            // 
            // gridPeriodosColumna10
            // 
            this.gridPeriodosColumna10.HeaderText = "Intereses causados verificados";
            this.gridPeriodosColumna10.MinimumWidth = 6;
            this.gridPeriodosColumna10.Name = "gridPeriodosColumna10";
            this.gridPeriodosColumna10.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna10.Width = 144;
            // 
            // gridPeriodosColumna11
            // 
            this.gridPeriodosColumna11.HeaderText = "Soporte de bases, pagos y novedades";
            this.gridPeriodosColumna11.MinimumWidth = 6;
            this.gridPeriodosColumna11.Name = "gridPeriodosColumna11";
            this.gridPeriodosColumna11.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPeriodosColumna11.Width = 248;
            // 
            // lblPeriodos
            // 
            this.lblPeriodos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPeriodos.Location = new System.Drawing.Point(8, 8);
            this.lblPeriodos.Name = "lblPeriodos";
            this.lblPeriodos.Size = new System.Drawing.Size(1026, 65);
            this.lblPeriodos.TabIndex = 1;
            this.lblPeriodos.Text = "Prepara las anualidades y los semestres. Completa cada base y su soporte. Registr" +
    "a pagos previos (cero si no hubo) e intereses verificados si hubo liquidaciones " +
    "parciales.";
            // 
            // btnPeriodos
            // 
            this.btnPeriodos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnPeriodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPeriodos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnPeriodos.FlatAppearance.BorderSize = 0;
            this.btnPeriodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeriodos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnPeriodos.Location = new System.Drawing.Point(8, 487);
            this.btnPeriodos.Name = "btnPeriodos";
            this.btnPeriodos.Size = new System.Drawing.Size(1026, 32);
            this.btnPeriodos.TabIndex = 2;
            this.btnPeriodos.Text = "Preparar períodos";
            this.btnPeriodos.UseVisualStyleBackColor = false;
            // 
            // tabPartidas
            // 
            this.tabPartidas.BackColor = System.Drawing.Color.White;
            this.tabPartidas.Controls.Add(this.gridPartidas);
            this.tabPartidas.Controls.Add(this.lblPartidas);
            this.tabPartidas.Location = new System.Drawing.Point(4, 29);
            this.tabPartidas.Name = "tabPartidas";
            this.tabPartidas.Padding = new System.Windows.Forms.Padding(8);
            this.tabPartidas.Size = new System.Drawing.Size(1042, 527);
            this.tabPartidas.TabIndex = 2;
            this.tabPartidas.Text = "Otros conceptos";
            // 
            // gridPartidas
            // 
            this.gridPartidas.BackgroundColor = System.Drawing.Color.White;
            this.gridPartidas.ColumnHeadersHeight = 29;
            this.gridPartidas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridPartidasColumna0,
            this.gridPartidasColumna1,
            this.gridPartidasColumna2});
            this.gridPartidas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPartidas.Location = new System.Drawing.Point(8, 51);
            this.gridPartidas.MultiSelect = false;
            this.gridPartidas.Name = "gridPartidas";
            this.gridPartidas.RowHeadersWidth = 51;
            this.gridPartidas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridPartidas.Size = new System.Drawing.Size(1026, 468);
            this.gridPartidas.TabIndex = 0;
            // 
            // gridPartidasColumna0
            // 
            this.gridPartidasColumna0.HeaderText = "Tipo";
            this.gridPartidasColumna0.MinimumWidth = 6;
            this.gridPartidasColumna0.Name = "gridPartidasColumna0";
            this.gridPartidasColumna0.Width = 200;
            // 
            // gridPartidasColumna1
            // 
            this.gridPartidasColumna1.HeaderText = "Detalle y referencia de soporte";
            this.gridPartidasColumna1.MinimumWidth = 6;
            this.gridPartidasColumna1.Name = "gridPartidasColumna1";
            this.gridPartidasColumna1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPartidasColumna1.Width = 380;
            // 
            // gridPartidasColumna2
            // 
            this.gridPartidasColumna2.HeaderText = "Importe COP";
            this.gridPartidasColumna2.MinimumWidth = 6;
            this.gridPartidasColumna2.Name = "gridPartidasColumna2";
            this.gridPartidasColumna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridPartidasColumna2.Width = 120;
            // 
            // lblPartidas
            // 
            this.lblPartidas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPartidas.Location = new System.Drawing.Point(8, 8);
            this.lblPartidas.Name = "lblPartidas";
            this.lblPartidas.Size = new System.Drawing.Size(1026, 43);
            this.lblPartidas.TabIndex = 1;
            this.lblPartidas.Text = "Registra factores ya incluidos en las bases y conceptos pendientes por separado. " +
    "Incluye la base legal o el soporte de cada deducción.";
            // 
            // tabResultado
            // 
            this.tabResultado.BackColor = System.Drawing.Color.White;
            this.tabResultado.Controls.Add(this.gridResultado);
            this.tabResultado.Controls.Add(this.lblTotales);
            this.tabResultado.Location = new System.Drawing.Point(4, 29);
            this.tabResultado.Name = "tabResultado";
            this.tabResultado.Padding = new System.Windows.Forms.Padding(8);
            this.tabResultado.Size = new System.Drawing.Size(1042, 527);
            this.tabResultado.TabIndex = 3;
            this.tabResultado.Text = "Resultados";
            // 
            // gridResultado
            // 
            this.gridResultado.AllowUserToAddRows = false;
            this.gridResultado.AllowUserToDeleteRows = false;
            this.gridResultado.BackgroundColor = System.Drawing.Color.White;
            this.gridResultado.ColumnHeadersHeight = 29;
            this.gridResultado.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridResultadoColumna0,
            this.gridResultadoColumna1,
            this.gridResultadoColumna2,
            this.gridResultadoColumna3,
            this.gridResultadoColumna4,
            this.gridResultadoColumna5,
            this.gridResultadoColumna6});
            this.gridResultado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridResultado.Location = new System.Drawing.Point(8, 8);
            this.gridResultado.MultiSelect = false;
            this.gridResultado.Name = "gridResultado";
            this.gridResultado.ReadOnly = true;
            this.gridResultado.RowHeadersVisible = false;
            this.gridResultado.RowHeadersWidth = 51;
            this.gridResultado.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResultado.Size = new System.Drawing.Size(1026, 461);
            this.gridResultado.TabIndex = 0;
            // 
            // gridResultadoColumna0
            // 
            this.gridResultadoColumna0.HeaderText = "Concepto";
            this.gridResultadoColumna0.MinimumWidth = 6;
            this.gridResultadoColumna0.Name = "gridResultadoColumna0";
            this.gridResultadoColumna0.ReadOnly = true;
            this.gridResultadoColumna0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridResultadoColumna0.Width = 254;
            // 
            // gridResultadoColumna1
            // 
            this.gridResultadoColumna1.HeaderText = "Período";
            this.gridResultadoColumna1.MinimumWidth = 6;
            this.gridResultadoColumna1.Name = "gridResultadoColumna1";
            this.gridResultadoColumna1.ReadOnly = true;
            this.gridResultadoColumna1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridResultadoColumna1.Width = 177;
            // 
            // gridResultadoColumna2
            // 
            this.gridResultadoColumna2.HeaderText = "Base mensual";
            this.gridResultadoColumna2.MinimumWidth = 6;
            this.gridResultadoColumna2.Name = "gridResultadoColumna2";
            this.gridResultadoColumna2.ReadOnly = true;
            this.gridResultadoColumna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridResultadoColumna2.Width = 105;
            // 
            // gridResultadoColumna3
            // 
            this.gridResultadoColumna3.HeaderText = "Días";
            this.gridResultadoColumna3.MinimumWidth = 6;
            this.gridResultadoColumna3.Name = "gridResultadoColumna3";
            this.gridResultadoColumna3.ReadOnly = true;
            this.gridResultadoColumna3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridResultadoColumna3.Width = 70;
            // 
            // gridResultadoColumna4
            // 
            this.gridResultadoColumna4.HeaderText = "Causado";
            this.gridResultadoColumna4.MinimumWidth = 6;
            this.gridResultadoColumna4.Name = "gridResultadoColumna4";
            this.gridResultadoColumna4.ReadOnly = true;
            this.gridResultadoColumna4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridResultadoColumna4.Width = 125;
            // 
            // gridResultadoColumna5
            // 
            this.gridResultadoColumna5.HeaderText = "Pagado";
            this.gridResultadoColumna5.MinimumWidth = 6;
            this.gridResultadoColumna5.Name = "gridResultadoColumna5";
            this.gridResultadoColumna5.ReadOnly = true;
            this.gridResultadoColumna5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridResultadoColumna5.Width = 125;
            // 
            // gridResultadoColumna6
            // 
            this.gridResultadoColumna6.HeaderText = "Saldo";
            this.gridResultadoColumna6.MinimumWidth = 6;
            this.gridResultadoColumna6.Name = "gridResultadoColumna6";
            this.gridResultadoColumna6.ReadOnly = true;
            this.gridResultadoColumna6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridResultadoColumna6.Width = 125;
            // 
            // lblTotales
            // 
            this.lblTotales.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotales.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotales.Location = new System.Drawing.Point(8, 469);
            this.lblTotales.Name = "lblTotales";
            this.lblTotales.Size = new System.Drawing.Size(1026, 50);
            this.lblTotales.TabIndex = 1;
            this.lblTotales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabHistorial
            // 
            this.tabHistorial.BackColor = System.Drawing.Color.White;
            this.tabHistorial.Controls.Add(this.gridHistorial);
            this.tabHistorial.Controls.Add(this.lblHistorial);
            this.tabHistorial.Controls.Add(this.btnDetalle);
            this.tabHistorial.Location = new System.Drawing.Point(4, 29);
            this.tabHistorial.Name = "tabHistorial";
            this.tabHistorial.Padding = new System.Windows.Forms.Padding(8);
            this.tabHistorial.Size = new System.Drawing.Size(1042, 527);
            this.tabHistorial.TabIndex = 4;
            this.tabHistorial.Text = "Historial";
            // 
            // gridHistorial
            // 
            this.gridHistorial.AllowUserToAddRows = false;
            this.gridHistorial.AllowUserToDeleteRows = false;
            this.gridHistorial.BackgroundColor = System.Drawing.Color.White;
            this.gridHistorial.ColumnHeadersHeight = 29;
            this.gridHistorial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gridHistorialColumna0,
            this.gridHistorialColumna1,
            this.gridHistorialColumna2,
            this.gridHistorialColumna3,
            this.gridHistorialColumna4,
            this.gridHistorialColumna5,
            this.gridHistorialColumna6,
            this.gridHistorialColumna7});
            this.gridHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistorial.Location = new System.Drawing.Point(8, 38);
            this.gridHistorial.MultiSelect = false;
            this.gridHistorial.Name = "gridHistorial";
            this.gridHistorial.ReadOnly = true;
            this.gridHistorial.RowHeadersVisible = false;
            this.gridHistorial.RowHeadersWidth = 51;
            this.gridHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridHistorial.Size = new System.Drawing.Size(1026, 449);
            this.gridHistorial.TabIndex = 0;
            // 
            // gridHistorialColumna0
            // 
            this.gridHistorialColumna0.HeaderText = "ID";
            this.gridHistorialColumna0.MinimumWidth = 6;
            this.gridHistorialColumna0.Name = "gridHistorialColumna0";
            this.gridHistorialColumna0.ReadOnly = true;
            this.gridHistorialColumna0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna0.Width = 54;
            // 
            // gridHistorialColumna1
            // 
            this.gridHistorialColumna1.HeaderText = "Contrato";
            this.gridHistorialColumna1.MinimumWidth = 6;
            this.gridHistorialColumna1.Name = "gridHistorialColumna1";
            this.gridHistorialColumna1.ReadOnly = true;
            this.gridHistorialColumna1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna1.Width = 155;
            // 
            // gridHistorialColumna2
            // 
            this.gridHistorialColumna2.HeaderText = "Ingreso";
            this.gridHistorialColumna2.MinimumWidth = 6;
            this.gridHistorialColumna2.Name = "gridHistorialColumna2";
            this.gridHistorialColumna2.ReadOnly = true;
            this.gridHistorialColumna2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna2.Width = 93;
            // 
            // gridHistorialColumna3
            // 
            this.gridHistorialColumna3.HeaderText = "Retiro";
            this.gridHistorialColumna3.MinimumWidth = 6;
            this.gridHistorialColumna3.Name = "gridHistorialColumna3";
            this.gridHistorialColumna3.ReadOnly = true;
            this.gridHistorialColumna3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna3.Width = 93;
            // 
            // gridHistorialColumna4
            // 
            this.gridHistorialColumna4.HeaderText = "Registro";
            this.gridHistorialColumna4.MinimumWidth = 6;
            this.gridHistorialColumna4.Name = "gridHistorialColumna4";
            this.gridHistorialColumna4.ReadOnly = true;
            this.gridHistorialColumna4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna4.Width = 130;
            // 
            // gridHistorialColumna5
            // 
            this.gridHistorialColumna5.HeaderText = "Administrador";
            this.gridHistorialColumna5.MinimumWidth = 6;
            this.gridHistorialColumna5.Name = "gridHistorialColumna5";
            this.gridHistorialColumna5.ReadOnly = true;
            this.gridHistorialColumna5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna5.Width = 105;
            // 
            // gridHistorialColumna6
            // 
            this.gridHistorialColumna6.HeaderText = "Bruto";
            this.gridHistorialColumna6.MinimumWidth = 6;
            this.gridHistorialColumna6.Name = "gridHistorialColumna6";
            this.gridHistorialColumna6.ReadOnly = true;
            this.gridHistorialColumna6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna6.Width = 125;
            // 
            // gridHistorialColumna7
            // 
            this.gridHistorialColumna7.HeaderText = "Neto";
            this.gridHistorialColumna7.MinimumWidth = 6;
            this.gridHistorialColumna7.Name = "gridHistorialColumna7";
            this.gridHistorialColumna7.ReadOnly = true;
            this.gridHistorialColumna7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridHistorialColumna7.Width = 125;
            // 
            // lblHistorial
            // 
            this.lblHistorial.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHistorial.Location = new System.Drawing.Point(8, 8);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Size = new System.Drawing.Size(1026, 30);
            this.lblHistorial.TabIndex = 1;
            this.lblHistorial.Text = "Selecciona un registro para consultar sus bases, valores y soportes.";
            // 
            // btnDetalle
            // 
            this.btnDetalle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnDetalle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetalle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDetalle.FlatAppearance.BorderSize = 0;
            this.btnDetalle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetalle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnDetalle.Location = new System.Drawing.Point(8, 487);
            this.btnDetalle.Name = "btnDetalle";
            this.btnDetalle.Size = new System.Drawing.Size(1026, 32);
            this.btnDetalle.TabIndex = 2;
            this.btnDetalle.Text = "Abrir detalle";
            this.btnDetalle.UseVisualStyleBackColor = false;
            // 
            // acciones
            // 
            this.acciones.Controls.Add(this.btnCalcular);
            this.acciones.Controls.Add(this.btnGuardar);
            this.acciones.Controls.Add(this.btnLimpiar);
            this.acciones.Controls.Add(this.btnHistorial);
            this.acciones.Controls.Add(this.btnCerrar);
            this.acciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acciones.Location = new System.Drawing.Point(15, 651);
            this.acciones.Name = "acciones";
            this.acciones.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.acciones.Size = new System.Drawing.Size(1050, 44);
            this.acciones.TabIndex = 2;
            this.acciones.WrapContents = false;
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(109)))), ((int)(((byte)(255)))));
            this.btnCalcular.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalcular.FlatAppearance.BorderSize = 0;
            this.btnCalcular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcular.ForeColor = System.Drawing.Color.White;
            this.btnCalcular.Location = new System.Drawing.Point(3, 9);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(105, 32);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(109)))), ((int)(((byte)(255)))));
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(114, 9);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(150, 32);
            this.btnGuardar.TabIndex = 1;
            this.btnGuardar.Text = "Guardar liquidación";
            this.btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnLimpiar.Location = new System.Drawing.Point(270, 9);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(105, 32);
            this.btnLimpiar.TabIndex = 2;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnHistorial
            // 
            this.btnHistorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnHistorial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistorial.FlatAppearance.BorderSize = 0;
            this.btnHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistorial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnHistorial.Location = new System.Drawing.Point(381, 9);
            this.btnHistorial.Name = "btnHistorial";
            this.btnHistorial.Size = new System.Drawing.Size(150, 32);
            this.btnHistorial.TabIndex = 3;
            this.btnHistorial.Text = "Consultar historial";
            this.btnHistorial.UseVisualStyleBackColor = false;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.btnCerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnCerrar.Location = new System.Drawing.Point(537, 9);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(105, 32);
            this.btnCerrar.TabIndex = 4;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            // 
            // FrmLiquidacionEmpleado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1080, 710);
            this.Controls.Add(this.raiz);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(36)))));
            this.MinimumSize = new System.Drawing.Size(760, 500);
            this.Name = "FrmLiquidacionEmpleado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Liquidación laboral";
            ((System.ComponentModel.ISupportInitialize)(this.errores)).EndInit();
            this.raiz.ResumeLayout(false);
            this.cabecera.ResumeLayout(false);
            this.pestanas.ResumeLayout(false);
            this.tabContrato.ResumeLayout(false);
            this.desplazamiento.ResumeLayout(false);
            this.desplazamiento.PerformLayout();
            this.datosContrato.ResumeLayout(false);
            this.datosContrato.PerformLayout();
            this.tabPeriodos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridPeriodos)).EndInit();
            this.tabPartidas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridPartidas)).EndInit();
            this.tabResultado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridResultado)).EndInit();
            this.tabHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHistorial)).EndInit();
            this.acciones.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
