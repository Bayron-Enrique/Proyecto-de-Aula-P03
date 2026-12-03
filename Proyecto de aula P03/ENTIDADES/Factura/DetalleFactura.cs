using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ENTIDADES
{
    public class DetalleFactura
    {
        public int DetalleFacturaID { get; set; }
        public decimal Cantidad { get; set; }
        public decimal ValorUnitario { get; set; }
        public int FacturaID { get; set; }
        public decimal PorcentajeIVA { get; set; }
        public decimal Descuento { get; set; }
        public string Descripcion { get; set; }
        public Articulo Articulo { get; set; }

        public DetalleFactura()
        {

        }

        public DetalleFactura(decimal cantidad, Articulo articulo)
        {
            Cantidad = cantidad;
            Articulo = articulo;
            ValorUnitario = articulo.PrecioVenta;
            PorcentajeIVA = articulo.PorcentajeIVA;
            Descripcion = articulo.Nombre;

        }

        public decimal Subtotal
        {
            get { return Math.Round(ValorUnitario * Cantidad, 2, MidpointRounding.AwayFromZero); }
        }

        public decimal SubtotalNeto
        {
            get { return Math.Round(Subtotal - Descuento, 2, MidpointRounding.AwayFromZero); }
        }

        public decimal ValorIVA
        {
            get { return Math.Round(SubtotalNeto * (PorcentajeIVA / 100), 2, MidpointRounding.AwayFromZero); }
        }

        public decimal Total
        {
            get { return Math.Round(SubtotalNeto + ValorIVA, 2, MidpointRounding.AwayFromZero); }
        }

        public override string ToString()
        {
            return $"|DetalleID: {DetalleFacturaID} " +
                $"|Articulo: {Descripcion} " +
                $"|Cantidad: {Cantidad:0.##} " +
                $"|Valor Unitario: {ValorUnitario} " +
                $"|Subtotal: {Subtotal}" +
                $"|IVA:({PorcentajeIVA}%): {ValorIVA}" +
                $"Total: {Total}";
        }
    }
}
