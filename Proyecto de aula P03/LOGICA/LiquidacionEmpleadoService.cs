using DATOS;
using ENTIDADES;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LOGICA
{
    public sealed class LiquidacionEmpleadoService
    {
        public const string Version = "CO-CST-30-360-v2";
        private const decimal Maximo = 999999999999999.99m;

        public static bool PuedeAcceder
        {
            get
            {
                Empleado actor = SesionActual.Empleado;
                return actor?.Activo == true && !SesionActual.EsRespaldo &&
                    !string.IsNullOrWhiteSpace(actor.Cedula) &&
                    string.Equals(actor.Cargo?.NombreCargo?.Trim(), "Administrador", StringComparison.OrdinalIgnoreCase);
            }
        }

        public List<Empleado> ConsultarEmpleados()
        {
            ExigirAdministrador();
            return ServicioEmpleados().Consultar();
        }

        public List<LiquidacionEmpleado> ConsultarHistorial(string cedula)
        {
            string actor = ExigirAdministrador();
            return new LiquidacionEmpleadoRepository().Consultar(actor, cedula);
        }

        public LiquidacionEmpleado BuscarLiquidacion(string cedula, int id)
        {
            string actor = ExigirAdministrador();
            return new LiquidacionEmpleadoRepository().BuscarId(actor, cedula, id);
        }

        public int Guardar(LiquidacionEmpleado liquidacion)
        {
            string actor = ExigirAdministrador();
            Requerir(liquidacion != null && liquidacion.Id == 0, "Selecciona una liquidación nueva.");
            Requerir(liquidacion.Retiro.Date <= DateTime.Today, "El retiro debe haber ocurrido para registrar una liquidación definitiva.");
            Calcular(liquidacion);
            Requerir(liquidacion.Motivo != MotivoRetiro.Vencimiento || liquidacion.PreavisoYProrrogasVerificados == true,
                "Confirma en el contrato que verificaste el preaviso aplicable y las posibles prórrogas antes de guardar.");
            Empleado empleado = ServicioEmpleados().BuscarCedula(liquidacion.Cedula?.Trim());
            Requerir(empleado != null, "El empleado seleccionado ya no está disponible.");
            liquidacion.Cedula = empleado.Cedula.Trim();
            liquidacion.NombreEmpleado = empleado.NombreCompleto;
            liquidacion.Cargo = empleado.Cargo?.NombreCargo;
            liquidacion.Activo = empleado.Activo;
            return new LiquidacionEmpleadoRepository().Guardar(actor, liquidacion);
        }

        public static List<PeriodoLaboral> GenerarPeriodos(DateTime ingreso, DateTime retiro)
        {
            ValidarFechas(ingreso.Date, retiro.Date);
            var periodos = new List<PeriodoLaboral>();
            for (int anio = ingreso.Year; anio <= retiro.Year; anio++)
            {
                AgregarPeriodo(periodos, ingreso.Date, retiro.Date, new DateTime(anio, 1, 1), new DateTime(anio, 12, 31), false);
                AgregarPeriodo(periodos, ingreso.Date, retiro.Date, new DateTime(anio, 1, 1), new DateTime(anio, 6, 30), true);
                AgregarPeriodo(periodos, ingreso.Date, retiro.Date, new DateTime(anio, 7, 1), new DateTime(anio, 12, 31), true);
            }
            return periodos;
        }

        // Cuenta 30 por cada mes calendario completo y los días calendario inclusivos de los meses parciales.
        // Los cortes de anualidades y semestres caen entre meses y conservan el total del contrato.
        public static int DiasComerciales(DateTime desde, DateTime hasta)
        {
            desde = desde.Date;
            hasta = hasta.Date;
            ValidarFechas(desde, hasta);
            int mesesEntre = (hasta.Year - desde.Year) * 12 + hasta.Month - desde.Month;
            int finPrimerMes = DateTime.DaysInMonth(desde.Year, desde.Month);
            if (mesesEntre == 0)
                return desde.Day == 1 && hasta.Day == finPrimerMes ? 30 : hasta.Day - desde.Day + 1;

            int diasIniciales = desde.Day == 1 ? 30 : finPrimerMes - desde.Day + 1;
            int diasFinales = hasta.Day == DateTime.DaysInMonth(hasta.Year, hasta.Month) ? 30 : hasta.Day;
            return diasIniciales + (mesesEntre - 1) * 30 + diasFinales;
        }

        public void Calcular(LiquidacionEmpleado datos)
        {
            ExigirAdministrador();
            if (datos == null) throw new ArgumentNullException(nameof(datos));
            datos.Conceptos = new List<ConceptoLiquidacion>();
            datos.TotalBruto = datos.Deducciones = datos.TotalNeto = 0;
            ValidarDatos(datos);

            var detalle = new List<ConceptoLiquidacion>();
            int diasServicio = datos.DiasServicioVerificados ?? DiasComerciales(datos.Ingreso, datos.Retiro);
            Requerir(diasServicio > 0, "El intervalo tiene cero días comerciales. Registra los días verificados y su soporte.");
            Requerir(datos.DiasSalario >= 0 && datos.DiasSalario <= diasServicio, "Los días de salario pendientes deben estar entre cero y los días de servicio.");
            Requerir(datos.DiasExcluidosVacaciones >= 0 && datos.DiasExcluidosVacaciones <= diasServicio, "Revisa los días excluidos de vacaciones.");
            Requerir(datos.DiasExcluidosVacaciones == 0 || !string.IsNullOrWhiteSpace(datos.SoporteDias),
                "Indica el motivo legal y las fechas de los días excluidos de vacaciones.");

            CalcularPeriodos(datos, diasServicio, detalle);
            decimal diasVacaciones = (diasServicio - datos.DiasExcluidosVacaciones) * 15m / 360m;
            decimal consumidas = datos.VacacionesDisfrutadas + datos.VacacionesCompensadas;
            Requerir(consumidas <= diasVacaciones, "Las vacaciones disfrutadas y compensadas superan los días causados.");
            Agregar(detalle, "Vacaciones", null, datos.BaseVacaciones, diasVacaciones,
                datos.BaseVacaciones * diasVacaciones / 30m, datos.BaseVacaciones * consumidas / 30m);
            decimal salarioPendiente = datos.SalarioVariable
                ? datos.SalarioVariablePendiente.Value
                : datos.Salario * datos.DiasSalario / 30m;
            Agregar(detalle, datos.SalarioVariable ? "Salario variable pendiente verificado" : "Salario básico pendiente",
                null, datos.SalarioVariable ? (decimal?)null : datos.Salario, datos.DiasSalario, salarioPendiente, 0);
            Agregar(detalle, "Auxilio de transporte pendiente", null, null, null, datos.AuxilioPendiente, 0);
            CalcularIndemnizacion(datos, diasServicio, detalle);

            decimal deducciones = 0;
            foreach (PartidaLaboral partida in datos.Partidas.Where(p => p.Tipo != TipoPartidaLaboral.FactorBase))
            {
                Agregar(detalle, NombrePartida(partida.Tipo) + " · " + partida.Soporte.Trim(), null, null, null, partida.Valor, 0);
                if (partida.Tipo == TipoPartidaLaboral.Deduccion) deducciones += partida.Valor;
            }

            decimal bruto = detalle.Sum(d => d.Pendiente) - deducciones;
            ValidarMonto(bruto, "Total bruto");
            Requerir(deducciones <= bruto, "Las deducciones superan el total bruto.");
            datos.Conceptos = detalle;
            datos.DiasServicio = diasServicio;
            datos.TotalBruto = bruto;
            datos.Deducciones = deducciones;
            datos.TotalNeto = bruto - deducciones;
            datos.VersionReglas = Version;
        }

        private static void CalcularPeriodos(LiquidacionEmpleado datos, int diasServicio, List<ConceptoLiquidacion> detalle)
        {
            List<PeriodoLaboral> esperados = GenerarPeriodos(datos.Ingreso, datos.Retiro);
            Requerir(datos.Periodos != null && datos.Periodos.Count == esperados.Count &&
                datos.Periodos.All(p => p != null), "Genera y verifica todos los períodos de prestaciones.");
            var periodos = datos.Periodos.OrderBy(p => p.Desde).ThenBy(p => p.EsPrima).ToArray();
            var limites = esperados.OrderBy(p => p.Desde).ThenBy(p => p.EsPrima).ToArray();
            int[] diasPorPeriodo = new int[periodos.Length];
            for (int i = 0; i < periodos.Length; i++)
            {
                PeriodoLaboral periodo = periodos[i];
                PeriodoLaboral esperado = limites[i];
                string etiqueta = EtiquetaPeriodo(periodo);
                Requerir(periodo.EsPrima == esperado.EsPrima && periodo.Desde == esperado.Desde && periodo.Hasta == esperado.Hasta,
                    "Los períodos deben cubrir el contrato sin duplicarse. Vuelve a generarlos.");
                int dias = periodo.DiasVerificados ?? DiasComerciales(periodo.Desde, periodo.Hasta);
                diasPorPeriodo[i] = dias;
                Requerir(dias >= 0 && dias <= (periodo.EsPrima ? 180 : 360), "Revisa los días verificados de " + etiqueta + ".");
                Requerir(periodo.DiasExcluidos >= 0 && periodo.DiasExcluidos <= dias &&
                    (!periodo.EsPrima || periodo.DiasExcluidos == 0), "Revisa los días excluidos de " + etiqueta + ". La prima no admite esta deducción.");
                Requerir(periodo.BaseSalarial > 0m && !string.IsNullOrWhiteSpace(periodo.Soporte), "Registra la base salarial verificada y su soporte en " + etiqueta + ".");
                ValidarMonto(periodo.BaseSalarial, "Base salarial del período");
                Requerir(periodo.Auxilio.HasValue, "Confirma el auxilio para " +
                    (periodo.EsPrima ? "la prima de " : "las cesantías de ") + etiqueta +
                    ". Registra el importe aplicable o escribe 0 si no corresponde.");
                ValidarMonto(periodo.Auxilio.Value, "Auxilio aplicable al período");
                ValidarMonto(periodo.PagoPrevio, "Pago previo del período");
                ValidarMonto(periodo.InteresesPagados, "Intereses previamente pagados");
                int causados = dias - periodo.DiasExcluidos;
                decimal baseMensual = periodo.BaseSalarial + periodo.Auxilio.Value;
                ValidarMonto(baseMensual, "Base total del período");
                decimal prestacion = baseMensual * causados / 360m;
                Agregar(detalle, periodo.EsPrima ? "Prima de servicios" : "Cesantías", etiqueta, baseMensual, causados, prestacion, periodo.PagoPrevio);
                if (periodo.EsPrima)
                {
                    Requerir(periodo.InteresesPagados == 0 && !periodo.InteresesCausadosVerificados.HasValue, "La prima no genera intereses de cesantías.");
                    continue;
                }

                bool pagoParcial = periodo.PagoPrevio > 0 && periodo.PagoPrevio < Redondear(prestacion);
                Requerir(!pagoParcial || periodo.InteresesCausadosVerificados.HasValue,
                    "En " + etiqueta + " hay un pago parcial de cesantías. Ingresa los intereses causados verificados y explica las liquidaciones parciales en el soporte.");
                decimal intereses = periodo.InteresesCausadosVerificados ?? (prestacion * 0.12m * causados / 360m);
                if (periodo.InteresesCausadosVerificados.HasValue) ValidarMonto(intereses, "Intereses causados verificados");
                Agregar(detalle, "Intereses de cesantías", etiqueta, null, causados, intereses, periodo.InteresesPagados);
            }

            var diasIndexados = periodos.Select((p, i) => new { p.EsPrima, Anio = p.Desde.Year, Dias = diasPorPeriodo[i] });
            Requerir(diasIndexados.Where(p => !p.EsPrima).Sum(p => p.Dias) == diasServicio &&
                diasIndexados.GroupBy(p => p.Anio).All(p => p.Where(x => x.EsPrima).Sum(x => x.Dias) == p.Where(x => !x.EsPrima).Sum(x => x.Dias)),
                "Los días de los semestres deben sumar los de cada anualidad y las anualidades deben sumar los días del contrato.");
        }

        private static void CalcularIndemnizacion(LiquidacionEmpleado datos, int diasServicio, List<ConceptoLiquidacion> detalle)
        {
            decimal dias = 0;
            if (datos.Motivo == MotivoRetiro.SinJustaCausa)
            {
                Requerir(datos.BaseIndemnizacion > 0, "Indica la base salarial verificada de la indemnización, sin auxilio.");
                switch (datos.TipoContrato)
                {
                    case TipoContratoLaboral.Indefinido:
                        bool menor = datos.BaseIndemnizacion < 10m * datos.Smmlv;
                        dias = (menor ? 30 : 20) + Math.Max(0, diasServicio - 360) * (menor ? 20m : 15m) / 360m;
                        break;
                    case TipoContratoLaboral.Fijo:
                        Requerir(datos.Vencimiento.Value.Date > datos.Retiro.Date, "El despido anticipado a término fijo requiere una fecha pactada posterior al retiro.");
                        dias = DiasComerciales(datos.Retiro.Date.AddDays(1), datos.Vencimiento.Value);
                        break;
                    case TipoContratoLaboral.ObraLabor:
                        Requerir(datos.DiasRestantesObra > 0 && !string.IsNullOrWhiteSpace(datos.SoporteObra),
                            "Indica los días estimados que faltaban para terminar la obra y justifica la estimación.");
                        dias = Math.Max(15, datos.DiasRestantesObra);
                        break;
                }
            }
            Agregar(detalle, "Indemnización", null, datos.Motivo == MotivoRetiro.SinJustaCausa ? datos.BaseIndemnizacion : (decimal?)null,
                dias, datos.BaseIndemnizacion * dias / 30m, 0);
        }

        private static void ValidarDatos(LiquidacionEmpleado datos)
        {
            Requerir(!string.IsNullOrWhiteSpace(datos.Cedula) && datos.Cedula.Trim().Length <= 10, "Selecciona un empleado.");
            datos.Contrato = datos.Contrato?.Trim().ToUpperInvariant();
            Requerir(!string.IsNullOrWhiteSpace(datos.Contrato) && datos.Contrato.Length <= 60, "Indica el identificador de contrato (máximo 60 caracteres).");
            ValidarFechas(datos.Ingreso.Date, datos.Retiro.Date);
            Requerir(Enum.IsDefined(typeof(TipoContratoLaboral), datos.TipoContrato) && Enum.IsDefined(typeof(MotivoRetiro), datos.Motivo), "Revisa el tipo de contrato y el motivo de retiro.");
            Requerir(datos.Regimen == RegimenLaboral.Ordinario && !datos.CasoEspecial && datos.Motivo != MotivoRetiro.Revision,
                "Este caso requiere revisión laboral manual. Las fórmulas ordinarias quedan suspendidas.");
            Requerir(datos.SaldosVerificados && !string.IsNullOrWhiteSpace(datos.SoporteBases),
                "Confirma la revisión de los saldos e indica el soporte de las bases y novedades salariales.");
            Requerir((datos.SalarioVariable || datos.Salario > 0) && datos.Smmlv > 0 && datos.BaseVacaciones > 0,
                "Indica el salario fijo cuando corresponda, el SMMLV aplicable y la base de vacaciones.");
            if (datos.SalarioVariable)
            {
                Requerir(datos.SalarioVariablePendiente.HasValue,
                    "Indica el saldo salarial variable verificado (escribe cero si está pagado) y su soporte. Separa las partidas que reportes en la otra pestaña.");
                ValidarMonto(datos.SalarioVariablePendiente.Value, "Salario variable pendiente");
            }
            foreach (decimal importe in new[] { datos.Salario, datos.Smmlv, datos.AuxilioMensual, datos.BaseVacaciones, datos.BaseIndemnizacion, datos.AuxilioPendiente })
                ValidarMonto(importe, "Importe salarial");
            Requerir(datos.VacacionesDisfrutadas >= 0 && datos.VacacionesCompensadas >= 0, "Los días de vacaciones utilizados no pueden ser negativos.");
            Requerir(!datos.DiasServicioVerificados.HasValue || (datos.DiasServicioVerificados > 0 && !string.IsNullOrWhiteSpace(datos.SoporteDias)),
                "Justifica los días de servicio verificados.");
            Requerir(datos.TipoContrato != TipoContratoLaboral.Fijo || (datos.Vencimiento.HasValue &&
                datos.Vencimiento.Value.Date >= datos.Retiro.Date && datos.Vencimiento.Value.Year < 9999),
                "Indica el vencimiento pactado del contrato fijo. Si el retiro es posterior, el contrato requiere revisión.");
            Requerir(datos.Motivo != MotivoRetiro.Vencimiento || (datos.TipoContrato == TipoContratoLaboral.Fijo && datos.Vencimiento.Value.Date == datos.Retiro.Date),
                "El vencimiento debe coincidir con la fecha de retiro de un contrato fijo válido.");
            Requerir(datos.Motivo != MotivoRetiro.FinObra || datos.TipoContrato == TipoContratoLaboral.ObraLabor,
                "La terminación de obra exige contrato por obra o labor.");
            Requerir(datos.DiasRestantesObra >= 0, "Los días restantes de obra no pueden ser negativos.");

            var claves = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Requerir(datos.Partidas != null, "Revisa los factores salariales y las partidas pendientes.");
            foreach (PartidaLaboral partida in datos.Partidas)
            {
                Requerir(partida != null && Enum.IsDefined(typeof(TipoPartidaLaboral), partida.Tipo) &&
                    !string.IsNullOrWhiteSpace(partida.Soporte) && partida.Valor > 0, "Cada partida requiere un tipo, un valor positivo y una referencia verificable.");
                Requerir(claves.Add(partida.Tipo + "|" + partida.Soporte.Trim()), "Hay una partida repetida. Distingue los períodos o referencias de soporte.");
                ValidarMonto(partida.Valor, NombrePartida(partida.Tipo));
            }
        }

        private static void Agregar(List<ConceptoLiquidacion> detalle, string nombre, string periodo, decimal? baseMensual, decimal? dias, decimal causado, decimal pagado)
        {
            decimal valor = Redondear(causado);
            decimal previo = Redondear(pagado);
            ValidarMonto(valor, nombre);
            Requerir(previo <= valor, "El pago previo de " + nombre + " " + periodo + " supera el valor causado. Verifica el período y sus bases.");
            detalle.Add(new ConceptoLiquidacion { Concepto = nombre, Periodo = periodo, BaseMensual = baseMensual, Dias = dias,
                Causado = valor, Pagado = previo, Pendiente = valor - previo });
        }

        public static string NombrePartida(TipoPartidaLaboral tipo)
        {
            switch (tipo)
            {
                case TipoPartidaLaboral.FactorBase: return "Factor incluido en bases";
                case TipoPartidaLaboral.HorasExtras: return "Horas extras";
                case TipoPartidaLaboral.Recargos: return "Recargos";
                case TipoPartidaLaboral.Comisiones: return "Comisiones";
                case TipoPartidaLaboral.OtroSalarial: return "Otro concepto salarial";
                case TipoPartidaLaboral.OtraObligacion: return "Otra obligación";
                case TipoPartidaLaboral.Deduccion: return "Deducción";
                default: throw new ArgumentOutOfRangeException(nameof(tipo));
            }
        }

        private static string EtiquetaPeriodo(PeriodoLaboral p)
        {
            return p.Desde.ToString("dd/MM/yyyy") + " al " + p.Hasta.ToString("dd/MM/yyyy");
        }

        private static void AgregarPeriodo(List<PeriodoLaboral> lista, DateTime ingreso, DateTime retiro, DateTime inicio, DateTime fin, bool prima)
        {
            if (fin >= ingreso && inicio <= retiro)
                lista.Add(new PeriodoLaboral { Desde = ingreso > inicio ? ingreso : inicio, Hasta = retiro < fin ? retiro : fin, EsPrima = prima });
        }

        private static decimal Redondear(decimal monto) => Math.Round(monto, 2, MidpointRounding.AwayFromZero);

        private static void ValidarFechas(DateTime inicio, DateTime fin)
        {
            Requerir(inicio <= fin && fin.Year < 9999, "La fecha final debe ser igual o posterior a la inicial y estar en un año válido.");
        }

        private static void ValidarMonto(decimal monto, string concepto)
        {
            Requerir(monto >= 0 && monto <= Maximo && monto == Redondear(monto), concepto + " debe ser un monto no negativo con hasta dos decimales.");
        }

        private static void Requerir(bool condicion, string mensaje)
        {
            if (!condicion) throw new ArgumentException(mensaje);
        }

        private static string ExigirAdministrador()
        {
            if (!PuedeAcceder) throw new UnauthorizedAccessException("Solo un administrador activo registrado puede acceder a liquidaciones laborales.");
            return SesionActual.Empleado.Cedula.Trim();
        }

        private static EmpleadoService ServicioEmpleados() => new EmpleadoService(new EmpleadoRepository(), new CargoRepository());
    }
}
