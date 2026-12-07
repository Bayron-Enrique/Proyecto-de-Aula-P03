using System;

namespace ENTIDADES
{
    public sealed class PeriodoLaboral
    {
        public bool EsPrima { get; set; }
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public decimal BaseSalarial { get; set; }
        public decimal? Auxilio { get; set; }
        public int DiasExcluidos { get; set; }
        public int? DiasVerificados { get; set; }
        public decimal PagoPrevio { get; set; }
        public decimal InteresesPagados { get; set; }
        public decimal? InteresesCausadosVerificados { get; set; }
        public string Soporte { get; set; }
    }
}
