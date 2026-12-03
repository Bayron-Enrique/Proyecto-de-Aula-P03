using System.Drawing;
using System.Windows.Forms;

namespace PRESENTACION
{
    partial class FrmConsumoRepuestosServicio
    {
        private DataGridView grid;
        private Button btnAceptar;
        private Button btnCancelar;
        private Label lblAyuda;

        private void InitializeComponent()
        {
            this.grid = new DataGridView();
            this.btnAceptar = new Button();
            this.btnCancelar = new Button();
            this.lblAyuda = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            this.lblAyuda.Dock = DockStyle.Top;
            this.lblAyuda.Height = 48;
            this.lblAyuda.Padding = new Padding(12, 12, 8, 4);
            this.lblAyuda.Text = "Indica la cantidad realmente utilizada. Escribe 0 si el repuesto no se usó.";
            this.lblAyuda.Font = new Font("Segoe UI", 9F);
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoGenerateColumns = false;
            this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = Color.White;
            this.grid.Dock = DockStyle.Fill;
            this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            this.grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "NombreRepuesto", HeaderText = "Repuesto", DataPropertyName = "NombreRepuesto", ReadOnly = true, FillWeight = 150 });
            this.grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "StockActual", HeaderText = "Stock disponible", DataPropertyName = "StockActual", ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            this.grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Precio", HeaderText = "Precio unitario", DataPropertyName = "Precio", ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            this.grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "PorcentajeIva", HeaderText = "IVA %", DataPropertyName = "PorcentajeIva", ReadOnly = true });
            this.grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "CantidadUsada", HeaderText = "Cantidad usada", DataPropertyName = "CantidadUsada", ReadOnly = false, DefaultCellStyle = new DataGridViewCellStyle { Format = "0.##" } });
            this.grid.CellValidating += Grid_CellValidating;
            this.btnAceptar.Text = "Confirmar";
            this.btnAceptar.Width = 110;
            this.btnAceptar.Height = 34;
            this.btnAceptar.DialogResult = DialogResult.None;
            this.btnAceptar.Click += Aceptar_Click;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Width = 100;
            this.btnCancelar.Height = 34;
            this.btnCancelar.DialogResult = DialogResult.Cancel;
            FlowLayoutPanel acciones = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
            acciones.Controls.Add(this.btnCancelar);
            acciones.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.grid);
            this.Controls.Add(acciones);
            this.Controls.Add(this.lblAyuda);
            this.AcceptButton = this.btnAceptar;
            this.CancelButton = this.btnCancelar;
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(760, 390);
            this.MinimumSize = new Size(620, 300);
            this.Font = new Font("Segoe UI", 9F);
            this.Text = "Confirmar consumo real de repuestos";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
