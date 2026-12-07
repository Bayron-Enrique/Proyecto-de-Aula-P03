namespace ENTIDADES
{
    public sealed class ConceptoLiquidacion
    {
        public string Concepto { get; set; }
        public string Periodo { get; set; }
        public decimal? BaseMensual { get; set; }
        public decimal? Dias { get; set; }
        public decimal Causado { get; set; }
        public decimal Pagado { get; set; }
        public decimal Pendiente { get; set; }
    }
}
