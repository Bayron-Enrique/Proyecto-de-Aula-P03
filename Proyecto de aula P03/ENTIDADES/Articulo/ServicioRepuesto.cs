namespace ENTIDADES
{
    public class ServicioRepuesto
    {
        public int ServicioArticuloId { get; set; }
        public int RepuestoArticuloId { get; set; }
        public string NombreRepuesto { get; set; }
        public decimal Precio { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal StockActual { get; set; }
        public decimal CantidadSugerida { get; set; }
        public decimal CantidadUsada { get; set; }
        public decimal SubtotalCalculado => System.Math.Round(Precio * CantidadUsada, 2, System.MidpointRounding.AwayFromZero);
        public decimal ValorIvaCalculado => System.Math.Round(SubtotalCalculado * PorcentajeIva / 100m, 2, System.MidpointRounding.AwayFromZero);
        public decimal TotalCalculado => SubtotalCalculado + ValorIvaCalculado;
    }
}
