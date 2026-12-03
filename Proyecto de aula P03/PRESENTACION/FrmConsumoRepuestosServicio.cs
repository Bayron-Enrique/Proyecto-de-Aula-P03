using ENTIDADES;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PRESENTACION
{
    public partial class FrmConsumoRepuestosServicio : Form
    {
        private readonly BindingList<ServicioRepuesto> items;

        public IList<ServicioRepuesto> Consumos { get; private set; }

        public FrmConsumoRepuestosServicio(IEnumerable<ServicioRepuesto> consumos)
        {
            InitializeComponent();
            items = new BindingList<ServicioRepuesto>((consumos ?? Enumerable.Empty<ServicioRepuesto>()).Select(x => new ServicioRepuesto
            {
                ServicioArticuloId = x.ServicioArticuloId, RepuestoArticuloId = x.RepuestoArticuloId,
                NombreRepuesto = x.NombreRepuesto, Precio = x.Precio, PorcentajeIva = x.PorcentajeIva,
                StockActual = x.StockActual, CantidadSugerida = x.CantidadSugerida, CantidadUsada = x.CantidadUsada
            }).ToList());
            grid.DataSource = items;
            Consumos = new List<ServicioRepuesto>();
        }

        private void Aceptar_Click(object sender, EventArgs e)
        {
            grid.EndEdit();
            foreach (ServicioRepuesto item in items)
            {
                if (item.CantidadUsada < 0m || item.CantidadUsada > item.StockActual)
                {
                    MessageBox.Show(this, "La cantidad usada debe ser cero o mayor y no superar el stock disponible.", "Revisar cantidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            Consumos = items.ToList();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Grid_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "CantidadUsada") return;
            decimal cantidad;
            if (!decimal.TryParse(Convert.ToString(e.FormattedValue), NumberStyles.Number, CultureInfo.CurrentCulture, out cantidad) || cantidad < 0m)
            {
                e.Cancel = true;
                MessageBox.Show(this, "Escribe una cantidad numérica igual o mayor que cero.", "Cantidad usada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ServicioRepuesto item = grid.Rows[e.RowIndex].DataBoundItem as ServicioRepuesto;
            if (item != null && cantidad > item.StockActual)
            {
                e.Cancel = true;
                MessageBox.Show(this, "La cantidad usada no puede superar el stock disponible (" + item.StockActual.ToString("0.##") + ").", "Stock insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
