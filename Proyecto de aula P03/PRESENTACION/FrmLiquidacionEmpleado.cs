using ENTIDADES;
using LOGICA;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PRESENTACION
{
    public partial class FrmLiquidacionEmpleado : Form
    {
        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-CO");
        private static readonly NumberStyles DecimalSimple = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        private readonly LiquidacionEmpleadoService servicio = new LiquidacionEmpleadoService();
        private readonly Validacion validacion = new Validacion();
        private LiquidacionEmpleado calculo;
        private bool cargando;
        private bool historica;
        private const string ConfirmacionVencimiento = "Verifiqué el preaviso aplicable y las posibles prórrogas";

        public string CedulaParaRevisar { get; private set; }

        public FrmLiquidacionEmpleado()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            Configurar();
        }

        public FrmLiquidacionEmpleado(Empleado empleado) : this()
        {
            Load += (s, e) => CargarEmpleados(empleado?.Cedula);
        }

        private void Configurar()
        {
            cmbTipo.Items.AddRange(new object[] { "Término indefinido", "Término fijo", "Obra o labor determinada" });
            cmbMotivo.Items.AddRange(new object[] { "Renuncia voluntaria", "Mutuo acuerdo", "Vencimiento", "Terminación de la obra",
                "Despido con justa causa", "Despido sin justa causa", "Otro caso sujeto a revisión" });
            cmbRegimen.Items.AddRange(new object[] { "Salario ordinario", "Salario integral", "Régimen especial", "Prestación de servicios" });
            var columna = (DataGridViewComboBoxColumn)gridPartidas.Columns[0];
            foreach (TipoPartidaLaboral tipo in Enum.GetValues(typeof(TipoPartidaLaboral)))
                columna.Items.Add(LiquidacionEmpleadoService.NombrePartida(tipo));
            foreach (DataGridView tabla in new[] { gridPeriodos, gridPartidas, gridResultado, gridHistorial })
                tabla.AutoGenerateColumns = false;
            EstiloUI.Aplicar(this);

            foreach (TextBox campo in datosContrato.Controls.OfType<TextBox>())
                campo.TextChanged += (s, e) => Invalidar();
            foreach (DateTimePicker campo in datosContrato.Controls.OfType<DateTimePicker>())
                campo.ValueChanged += (s, e) => Invalidar();
            foreach (ComboBox campo in datosContrato.Controls.OfType<ComboBox>())
                campo.SelectedIndexChanged += (s, e) => { ActualizarCampos(); Invalidar(); };
            foreach (CheckBox campo in datosContrato.Controls.OfType<CheckBox>().Where(c => c != chkVencimientoVerificado))
                campo.CheckedChanged += (s, e) => Invalidar();
            foreach (DateTimePicker campo in new[] { dtIngreso, dtRetiro, dtVencimiento })
                campo.ValueChanged += (s, e) => ReiniciarConfirmacionVencimiento();
            cmbTipo.SelectedIndexChanged += (s, e) => ReiniciarConfirmacionVencimiento();
            cmbMotivo.SelectedIndexChanged += (s, e) => ReiniciarConfirmacionVencimiento();
            txtContrato.TextChanged += (s, e) => ReiniciarConfirmacionVencimiento();
            txtAuxilio.TextChanged += (s, e) => MostrarReferenciaAuxilio();
            chkSalarioVariable.CheckedChanged += (s, e) => ActualizarCampos();
            cmbEmpleado.SelectedIndexChanged += (s, e) =>
            {
                if (cargando) return;
                Limpiar();
                gridHistorial.Rows.Clear();
            };
            foreach (DataGridView tabla in new[] { gridPeriodos, gridPartidas })
            {
                tabla.CellBeginEdit += (s, e) => Invalidar();
                tabla.CellValueChanged += (s, e) => Invalidar();
                tabla.UserDeletedRow += (s, e) => Invalidar();
            }
            btnCalcular.Click += (s, e) => Ejecutar(Calcular);
            btnGuardar.Click += (s, e) => Ejecutar(Guardar);
            btnLimpiar.Click += (s, e) => Limpiar();
            btnHistorial.Click += (s, e) => Ejecutar(ConsultarHistorial);
            btnDetalle.Click += (s, e) => Ejecutar(AbrirDetalle);
            gridHistorial.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Ejecutar(AbrirDetalle); };
            btnPeriodos.Click += (s, e) => Ejecutar(PrepararPeriodos);
            btnCerrar.Click += (s, e) => Close();
            Limpiar();
        }

        private void CargarEmpleados(string cedula)
        {
            if (!LiquidacionEmpleadoService.PuedeAcceder)
            {
                MessageBox.Show(this, "Se requiere un administrador activo registrado.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            Ejecutar(() =>
            {
                var empleados = servicio.ConsultarEmpleados().OrderBy(p => p.NombreCompleto).ToList();
                cargando = true;
                try
                {
                    cmbEmpleado.DataSource = empleados.Select(p => new
                    {
                        Empleado = p,
                        Etiqueta = p.NombreCompleto + " · " + p.Cedula.Trim()
                    }).ToList();
                    cmbEmpleado.DisplayMember = "Etiqueta";
                    cmbEmpleado.ValueMember = "Empleado";
                    cmbEmpleado.SelectedIndex = empleados.FindIndex(p => p.Cedula.Trim() == cedula?.Trim());
                }
                finally { cargando = false; }
                MostrarEmpleado();
            });
        }

        private Empleado Seleccionado => cmbEmpleado.SelectedValue as Empleado;

        private void MostrarEmpleado()
        {
            Empleado empleado = Seleccionado;
            lblEmpleado.Text = empleado == null ? "Selecciona un empleado por nombre o cédula." :
                Identificacion(empleado.Cedula, empleado.NombreCompleto, empleado.Cargo?.NombreCargo, empleado.Activo);
        }

        private static string Identificacion(string cedula, string nombre, string cargo, bool activo)
        {
            return $"{cedula}  |  {nombre}  |  {cargo}  |  {(activo ? "Activo" : "Inactivo")}";
        }

        private void ActualizarCampos()
        {
            bool fijo = cmbTipo.SelectedIndex == (int)TipoContratoLaboral.Fijo;
            bool despido = cmbMotivo.SelectedIndex == (int)MotivoRetiro.SinJustaCausa;
            dtVencimiento.Enabled = fijo;
            chkVencimientoVerificado.Visible = fijo && cmbMotivo.SelectedIndex == (int)MotivoRetiro.Vencimiento;
            txtBaseIndemnizacion.Enabled = despido;
            txtSalarioVariablePendiente.Enabled = chkSalarioVariable.Checked;
            txtDiasObra.Enabled = txtSoporteObra.Enabled = despido && cmbTipo.SelectedIndex == (int)TipoContratoLaboral.ObraLabor;
        }

        private void ReiniciarConfirmacionVencimiento()
        {
            if (!cargando && !historica) chkVencimientoVerificado.Checked = false;
        }

        private void MostrarReferenciaAuxilio()
        {
            lblPeriodos.Text = "Indica el auxilio que integra cada base. Escribe 0 si no corresponde. Una celda vacía queda pendiente de revisión." +
                "\r\nAuxilio mensual al retiro (referencia): " + txtAuxilio.Text +
                ". Revisa los importes de cada período y registra los pagos y soportes.";
        }

        private void Invalidar()
        {
            if (cargando || historica) return;
            calculo = null;
            btnGuardar.Enabled = false;
            gridResultado.Rows.Clear();
            lblTotales.Text = "Calcula la liquidación para revisar los resultados.";
        }

        private void Limpiar()
        {
            cargando = true;
            try
            {
                ModoHistorico(false);
                errores.Clear();
                foreach (TextBox campo in datosContrato.Controls.OfType<TextBox>()) campo.Clear();
                foreach (TextBox campo in new[] { txtAuxilio, txtDiasSalario, txtAuxilioPendiente, txtVacacionesDisfrutadas,
                    txtVacacionesCompensadas, txtExcluidosVacaciones }) campo.Text = "0";
                dtIngreso.Value = dtRetiro.Value = dtVencimiento.Value = DateTime.Today;
                cmbTipo.SelectedIndex = cmbMotivo.SelectedIndex = cmbRegimen.SelectedIndex = -1;
                ActualizarCampos();
                chkEspecial.Checked = chkVerificado.Checked = chkSalarioVariable.Checked = false;
                chkVencimientoVerificado.Checked = false;
                chkVencimientoVerificado.Text = ConfirmacionVencimiento;
                gridPeriodos.Rows.Clear();
                gridPartidas.Rows.Clear();
                MostrarEmpleado();
                pestanas.SelectedTab = tabContrato;
            }
            finally { cargando = false; }
            Invalidar();
        }

        private void ModoHistorico(bool mostrar)
        {
            historica = mostrar;
            datosContrato.Enabled = !mostrar;
            gridPeriodos.ReadOnly = mostrar;
            gridPartidas.ReadOnly = mostrar;
            gridPartidas.AllowUserToAddRows = gridPartidas.AllowUserToDeleteRows = !mostrar;
            btnCalcular.Enabled = btnPeriodos.Enabled = !mostrar;
            btnGuardar.Enabled = false;
        }

        private void PrepararPeriodos()
        {
            var periodos = LiquidacionEmpleadoService.GenerarPeriodos(dtIngreso.Value, dtRetiro.Value);
            if (gridPeriodos.Rows.Count > 0 && MessageBox.Show(this, "¿Reemplazar los datos de los períodos?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            gridPeriodos.Rows.Clear();
            foreach (PeriodoLaboral periodo in periodos)
                MostrarPeriodo(periodo, LiquidacionEmpleadoService.DiasComerciales(periodo.Desde, periodo.Hasta));
            Invalidar();
            pestanas.SelectedTab = tabPeriodos;
        }

        private void MostrarPeriodo(PeriodoLaboral p, decimal? diasOriginales)
        {
            int fila = gridPeriodos.Rows.Add(p.EsPrima ? "Prima" : "Cesantías", p.Desde.ToString("dd/MM/yyyy"), p.Hasta.ToString("dd/MM/yyyy"),
                Numero(diasOriginales), p.BaseSalarial == 0 ? "" : Numero(p.BaseSalarial), Numero(p.Auxilio),
                p.DiasExcluidos, p.DiasVerificados, Numero(p.PagoPrevio), p.EsPrima ? "—" : Numero(p.InteresesPagados),
                p.EsPrima ? "—" : Numero(p.InteresesCausadosVerificados), p.Soporte);
            DataGridViewRow row = gridPeriodos.Rows[fila];
            row.Tag = p;
            if (p.EsPrima) row.Cells[6].ReadOnly = row.Cells[9].ReadOnly = row.Cells[10].ReadOnly = true;
        }

        private LiquidacionEmpleado LeerEntrada()
        {
            errores.Clear();
            bool incompleto = validacion.ValidarCampoVacioEspecificoCombo(cmbEmpleado, errores);
            foreach (ComboBox combo in new[] { cmbTipo, cmbMotivo, cmbRegimen })
                incompleto |= validacion.ValidarCampoVacioEspecificoCombo(combo, errores);
            if (!chkSalarioVariable.Checked) incompleto |= validacion.ValidarCampoVacioEspecifico(txtSalario, errores);
            foreach (TextBox texto in new[] { txtContrato, txtMinimo, txtBaseVacaciones, txtSoporteBases })
                incompleto |= validacion.ValidarCampoVacioEspecifico(texto, errores);
            if (incompleto)
            {
                pestanas.SelectedTab = tabContrato;
                throw new ArgumentException("Completa la identificación, el contrato y las bases salariales obligatorias.");
            }
            Empleado empleado = Seleccionado;
            var datos = new LiquidacionEmpleado
            {
                Cedula = empleado.Cedula.Trim(), NombreEmpleado = empleado.NombreCompleto,
                Cargo = empleado.Cargo?.NombreCargo, Activo = empleado.Activo, Contrato = txtContrato.Text,
                Ingreso = dtIngreso.Value.Date, Retiro = dtRetiro.Value.Date, Motivo = (MotivoRetiro)cmbMotivo.SelectedIndex,
                TipoContrato = (TipoContratoLaboral)cmbTipo.SelectedIndex, Regimen = (RegimenLaboral)cmbRegimen.SelectedIndex,
                Vencimiento = dtVencimiento.Enabled ? dtVencimiento.Value.Date : (DateTime?)null, CasoEspecial = chkEspecial.Checked,
                Salario = Monto(txtSalario), Smmlv = Monto(txtMinimo), AuxilioMensual = Monto(txtAuxilio),
                SalarioVariable = chkSalarioVariable.Checked,
                SalarioVariablePendiente = chkSalarioVariable.Checked ? LeerDecimal(txtSalarioVariablePendiente.Text, txtSalarioVariablePendiente.AccessibleName) : null,
                BaseVacaciones = Monto(txtBaseVacaciones), BaseIndemnizacion = txtBaseIndemnizacion.Enabled ? Monto(txtBaseIndemnizacion) : 0,
                SoporteBases = txtSoporteBases.Text.Trim(), DiasSalario = Entero(txtDiasSalario.Text, txtDiasSalario.AccessibleName) ?? 0,
                AuxilioPendiente = Monto(txtAuxilioPendiente), VacacionesDisfrutadas = Monto(txtVacacionesDisfrutadas),
                VacacionesCompensadas = Monto(txtVacacionesCompensadas), SaldosVerificados = chkVerificado.Checked,
                DiasExcluidosVacaciones = Entero(txtExcluidosVacaciones.Text, txtExcluidosVacaciones.AccessibleName) ?? 0,
                DiasServicioVerificados = Entero(txtDiasVerificados.Text, txtDiasVerificados.AccessibleName),
                SoporteDias = txtSoporteDias.Text.Trim(),
                DiasRestantesObra = txtDiasObra.Enabled ? Entero(txtDiasObra.Text, txtDiasObra.AccessibleName) ?? 0 : 0,
                SoporteObra = txtSoporteObra.Enabled ? txtSoporteObra.Text.Trim() : null
            };

            gridPeriodos.EndEdit();
            foreach (DataGridViewRow fila in gridPeriodos.Rows)
            {
                var p = (PeriodoLaboral)fila.Tag;
                datos.Periodos.Add(new PeriodoLaboral
                {
                    EsPrima = p.EsPrima, Desde = p.Desde, Hasta = p.Hasta,
                    BaseSalarial = Monto(fila, 4) ?? 0, Auxilio = Monto(fila, 5),
                    DiasExcluidos = Entero(TextoCelda(fila, 6), "Días excluidos") ?? 0,
                    DiasVerificados = Entero(TextoCelda(fila, 7), "Días verificados"),
                    PagoPrevio = Monto(fila, 8) ?? 0,
                    InteresesPagados = p.EsPrima ? 0 : Monto(fila, 9) ?? 0,
                    InteresesCausadosVerificados = p.EsPrima ? null : Monto(fila, 10),
                    Soporte = TextoCelda(fila, 11)
                });
            }
            gridPartidas.EndEdit();
            foreach (DataGridViewRow fila in gridPartidas.Rows)
            {
                if (fila.IsNewRow || fila.Cells.Cast<DataGridViewCell>().All(c => string.IsNullOrWhiteSpace(Convert.ToString(c.Value)))) continue;
                string etiqueta = TextoCelda(fila, 0);
                if (string.IsNullOrWhiteSpace(etiqueta)) throw new ArgumentException($"Selecciona el tipo de la partida {fila.Index + 1}.");
                var tipo = Enum.GetValues(typeof(TipoPartidaLaboral)).Cast<TipoPartidaLaboral>()
                    .Single(t => LiquidacionEmpleadoService.NombrePartida(t) == etiqueta);
                datos.Partidas.Add(new PartidaLaboral { Tipo = tipo, Soporte = TextoCelda(fila, 1), Valor = Monto(fila, 2) ?? 0 });
            }
            return datos;
        }

        private void Calcular()
        {
            Invalidar();
            LiquidacionEmpleado entrada = LeerEntrada();
            servicio.Calcular(entrada);
            calculo = entrada;
            MostrarResultado(entrada);
            btnGuardar.Enabled = true;
        }

        private void Guardar()
        {
            if (calculo == null || historica) throw new InvalidOperationException("Calcula y revisa los resultados antes de guardar.");
            if (calculo.Motivo == MotivoRetiro.Vencimiento)
            {
                if (!chkVencimientoVerificado.Checked)
                {
                    pestanas.SelectedTab = tabContrato;
                    chkVencimientoVerificado.Focus();
                    throw new ArgumentException("Confirma que verificaste el preaviso aplicable y las posibles prórrogas antes de guardar.");
                }
                calculo.PreavisoYProrrogasVerificados = true;
            }
            if (MessageBox.Show(this, $"¿Registrar la liquidación definitiva del contrato {calculo.Contrato} por {Moneda(calculo.TotalNeto)}?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            int id = servicio.Guardar(calculo);
            calculo.Id = id;
            ModoHistorico(true);
            lblTotales.Text += $"\r\nLiquidación #{id} registrada · {calculo.NombreEmpleado} · Contrato {calculo.Contrato}";
            if (MessageBox.Show(this, $"Liquidación #{id} registrada para {calculo.NombreEmpleado} ({calculo.Cedula}), contrato {calculo.Contrato}. " +
                "¿Volver a su ficha en Empleados para revisar su estado?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                CedulaParaRevisar = calculo.Cedula;
                Close();
            }
        }

        private void ConsultarHistorial()
        {
            gridHistorial.Rows.Clear();
            Empleado empleado = Seleccionado;
            if (empleado == null) throw new ArgumentException("Selecciona el empleado cuyo historial deseas consultar.");
            foreach (LiquidacionEmpleado p in servicio.ConsultarHistorial(empleado.Cedula))
            {
                int i = gridHistorial.Rows.Add(p.Id, p.Contrato, p.Ingreso.ToString("dd/MM/yyyy"), p.Retiro.ToString("dd/MM/yyyy"),
                    p.FechaRegistro.ToString("dd/MM/yyyy HH:mm"), p.Responsable, Moneda(p.TotalBruto), Moneda(p.TotalNeto));
                gridHistorial.Rows[i].Tag = p.Id;
            }
            gridHistorial.ClearSelection();
            gridHistorial.CurrentCell = null;
            lblHistorial.Text = gridHistorial.Rows.Count == 0 ? "Este empleado no tiene liquidaciones registradas." :
                "Selecciona un registro para consultar sus bases, valores y soportes.";
            pestanas.SelectedTab = tabHistorial;
        }

        private void AbrirDetalle()
        {
            if (Seleccionado == null || gridHistorial.SelectedRows.Count == 0) throw new ArgumentException("Selecciona una liquidación del historial.");
            int id = (int)gridHistorial.SelectedRows[0].Tag;
            LiquidacionEmpleado p = servicio.BuscarLiquidacion(Seleccionado.Cedula, id);
            if (p == null) throw new InvalidOperationException("La liquidación seleccionada ya no está disponible.");
            MostrarDetalleHistorico(p);
        }

        private void MostrarDetalleHistorico(LiquidacionEmpleado p)
        {
            cargando = true;
            try
            {
                ModoHistorico(true);
                errores.Clear();
                calculo = null;
                lblEmpleado.Text = Identificacion(p.Cedula, p.NombreEmpleado, p.Cargo, p.Activo);
                txtContrato.Text = p.Contrato;
                dtIngreso.Value = p.Ingreso;
                dtRetiro.Value = p.Retiro;
                dtVencimiento.Value = p.Vencimiento ?? p.Retiro;
                cmbTipo.SelectedIndex = (int)p.TipoContrato;
                cmbMotivo.SelectedIndex = (int)p.Motivo;
                cmbRegimen.SelectedIndex = (int)p.Regimen;
                chkVencimientoVerificado.Checked = p.PreavisoYProrrogasVerificados == true;
                chkVencimientoVerificado.Text = p.PreavisoYProrrogasVerificados.HasValue
                    ? ConfirmacionVencimiento
                    : "El registro histórico no incluye una confirmación de preaviso y prórrogas";
                chkEspecial.Checked = p.CasoEspecial;
                chkVerificado.Checked = p.SaldosVerificados;
                txtSalario.Text = Numero(p.Salario);
                chkSalarioVariable.Checked = p.SalarioVariable;
                txtSalarioVariablePendiente.Text = Numero(p.SalarioVariablePendiente);
                txtMinimo.Text = Numero(p.Smmlv);
                txtAuxilio.Text = Numero(p.AuxilioMensual);
                txtBaseVacaciones.Text = Numero(p.BaseVacaciones);
                txtBaseIndemnizacion.Text = Numero(p.BaseIndemnizacion);
                txtSoporteBases.Text = p.SoporteBases;
                txtDiasSalario.Text = p.DiasSalario.ToString(Cultura);
                txtAuxilioPendiente.Text = Numero(p.AuxilioPendiente);
                txtVacacionesDisfrutadas.Text = Numero(p.VacacionesDisfrutadas);
                txtVacacionesCompensadas.Text = Numero(p.VacacionesCompensadas);
                txtExcluidosVacaciones.Text = p.DiasExcluidosVacaciones.ToString(Cultura);
                txtDiasVerificados.Text = p.DiasServicioVerificados?.ToString(Cultura);
                txtSoporteDias.Text = p.SoporteDias;
                txtDiasObra.Text = p.DiasRestantesObra.ToString(Cultura);
                txtSoporteObra.Text = p.SoporteObra;
                gridPeriodos.Rows.Clear();
                MostrarPeriodosHistoricos(p);
                gridPartidas.Rows.Clear();
                foreach (PartidaLaboral partida in p.Partidas)
                    gridPartidas.Rows.Add(LiquidacionEmpleadoService.NombrePartida(partida.Tipo), partida.Soporte, Numero(partida.Valor));
                MostrarResultado(p);
            }
            finally { cargando = false; }
        }

        private void MostrarPeriodosHistoricos(LiquidacionEmpleado p)
        {
            // En v1 y v2 se guardó un concepto principal por período, en orden por fecha y tipo.
            // La etiqueta del concepto conserva el separador de fechas del equipo que guardó el registro.
            var periodos = p.Periodos.OrderBy(periodo => periodo.Desde).ThenBy(periodo => periodo.EsPrima).ToArray();
            var conceptos = p.Conceptos.Where(c => c.Concepto == "Prima de servicios" || c.Concepto == "Cesantías").ToArray();
            for (int i = 0; i < periodos.Length; i++)
            {
                PeriodoLaboral periodo = periodos[i];
                string nombre = periodo.EsPrima ? "Prima de servicios" : "Cesantías";
                decimal? diasCausados = conceptos.Length == periodos.Length && conceptos[i].Concepto == nombre
                    ? conceptos[i].Dias : null;
                MostrarPeriodo(periodo, diasCausados + periodo.DiasExcluidos);
            }
        }

        private void MostrarResultado(LiquidacionEmpleado datos)
        {
            gridResultado.Rows.Clear();
            foreach (ConceptoLiquidacion concepto in datos.Conceptos)
            {
                gridResultado.Rows.Add(concepto.Concepto, concepto.Periodo, Moneda(concepto.BaseMensual), Numero(concepto.Dias),
                    Moneda(concepto.Causado), Moneda(concepto.Pagado), Moneda(concepto.Pendiente));
            }
            lblTotales.Text = $"Días de servicio: {datos.DiasServicio}    Bruto: {Moneda(datos.TotalBruto)}    Deducciones: {Moneda(datos.Deducciones)}    Neto a pagar: {Moneda(datos.TotalNeto)}";
            if (datos.Id > 0) lblTotales.Text += $"\r\nRegistro #{datos.Id} · {datos.FechaRegistro:dd/MM/yyyy HH:mm} · {datos.Responsable} · {datos.VersionReglas}";
            pestanas.SelectedTab = tabResultado;
        }

        private void Ejecutar(Action accion)
        {
            try { accion(); }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show(this, "No se pudo completar la operación. Verifica la conexión a Oracle y que la migración del módulo esté instalada.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Numero(decimal? valor) => valor?.ToString("0.####", Cultura) ?? "";
        private static string Moneda(decimal? valor) => valor?.ToString("C2", Cultura) ?? "";
        private static string TextoCelda(DataGridViewRow fila, int columna) => Convert.ToString(fila.Cells[columna].Value, Cultura)?.Trim();
        private static decimal Monto(TextBox texto) => LeerDecimal(texto.Text, texto.AccessibleName) ?? 0;
        private static decimal? Monto(DataGridViewRow fila, int columna)
        {
            return LeerDecimal(TextoCelda(fila, columna), fila.DataGridView.Columns[columna].HeaderText + " (fila " + (fila.Index + 1) + ")");
        }

        private static decimal? LeerDecimal(string texto, string campo)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            if (decimal.TryParse(texto.Trim(), DecimalSimple, Cultura, out decimal valor)) return valor;
            throw new ArgumentException(campo + " requiere un número sin separador de miles y con coma decimal cuando corresponda.");
        }

        private static int? Entero(string texto, string campo)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            if (int.TryParse(texto.Trim(), NumberStyles.Integer, Cultura, out int valor)) return valor;
            throw new ArgumentException(campo + " requiere un número entero.");
        }
    }
}
