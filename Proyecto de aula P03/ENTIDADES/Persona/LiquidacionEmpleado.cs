using System;
using System.Collections.Generic;

namespace ENTIDADES
{
    public sealed class LiquidacionEmpleado
    {
        public int Id { get; set; }
        public string Cedula { get; set; }
        public string NombreEmpleado { get; set; }
        public string Cargo { get; set; }
        public bool Activo { get; set; }
        public string Contrato { get; set; }
        public DateTime Ingreso { get; set; }
        public DateTime Retiro { get; set; }
        public TipoContratoLaboral TipoContrato { get; set; }
        public MotivoRetiro Motivo { get; set; }
        public RegimenLaboral Regimen { get; set; }
        public DateTime? Vencimiento { get; set; }
        public bool? PreavisoYProrrogasVerificados { get; set; }
        public bool CasoEspecial { get; set; }
        public decimal Salario { get; set; }
        public bool SalarioVariable { get; set; }
        public decimal? SalarioVariablePendiente { get; set; }
        public decimal Smmlv { get; set; }
        public decimal AuxilioMensual { get; set; }
        public decimal BaseVacaciones { get; set; }
        public decimal BaseIndemnizacion { get; set; }
        public string SoporteBases { get; set; }
        public int DiasSalario { get; set; }
        public decimal AuxilioPendiente { get; set; }
        public int DiasExcluidosVacaciones { get; set; }
        public decimal VacacionesDisfrutadas { get; set; }
        public decimal VacacionesCompensadas { get; set; }
        public int DiasRestantesObra { get; set; }
        public string SoporteObra { get; set; }
        public bool SaldosVerificados { get; set; }
        public int? DiasServicioVerificados { get; set; }
        public string SoporteDias { get; set; }
        public List<PeriodoLaboral> Periodos { get; set; } = new List<PeriodoLaboral>();
        public List<PartidaLaboral> Partidas { get; set; } = new List<PartidaLaboral>();
        public List<ConceptoLiquidacion> Conceptos { get; set; } = new List<ConceptoLiquidacion>();
        public decimal TotalBruto { get; set; }
        public decimal Deducciones { get; set; }
        public decimal TotalNeto { get; set; }
        public int DiasServicio { get; set; }
        public string VersionReglas { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Responsable { get; set; }
    }
}
