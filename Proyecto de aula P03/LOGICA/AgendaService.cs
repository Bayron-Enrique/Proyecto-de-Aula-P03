using DATOS;
using ENTIDADES;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LOGICA
{
    public class AgendaService
    {
        public int TotalCitasPendientes() { SesionActual.VerificarEmpleado(); return repositorio.ContarPendientes(); }
        AgendaRepository repositorio;
        ClienteRepository clienteRepositorio;
        VehiculoRepository vehiculoRepositorio;
        EmpleadoRepository empleadoRepositorio;
        ArticuloRepository articuloRepositorio;

        public AgendaService(AgendaRepository repositorio, ClienteRepository clienteRepositorio, VehiculoRepository vehiculoRepositorio, EmpleadoRepository empleadoRepositorio, ArticuloRepository articuloRepositorio)
        {
            this.repositorio = repositorio;
            this.clienteRepositorio = clienteRepositorio;
            this.vehiculoRepositorio = vehiculoRepositorio;
            this.empleadoRepositorio = empleadoRepositorio;
            this.articuloRepositorio = articuloRepositorio;
        }

        public List<Agenda> ConsultarPorClienteCedula(string cedula)
        {
            SesionActual.VerificarEmpleado();
            return ConsultarParaClienteVinculado(cedula);
        }

        internal List<Agenda> ConsultarParaClienteVinculado(string cedula)
        {
            return repositorio.Consultar().Where(a => a.Vehiculo != null && a.Vehiculo.Cliente != null &&
                string.Equals(a.Vehiculo.Cliente.Cedula, cedula, StringComparison.Ordinal)).ToList();
        }

        public string Guardar(DateTime fecha, string comentario, string estado, string placa, string cedulaEmpleado, int servicioId)
        {
            return GuardarOActualizar(0, fecha, comentario, estado, placa, cedulaEmpleado, servicioId);
        }

        public Agenda AgendarCliente(string cedulaCliente, string placa, int servicioId, DateTime fecha,
            DateTime ahora, out string mensaje, out bool puedeCambiarFecha)
        {
            mensaje = null;
            puedeCambiarFecha = false;
            fecha = new DateTime(fecha.Year, fecha.Month, fecha.Day, fecha.Hour, fecha.Minute, 0);
            if (fecha <= ahora || fecha > ahora.AddYears(5))
            {
                mensaje = "Selecciona una fecha y hora futura dentro de los próximos cinco años.";
                puedeCambiarFecha = true;
                return null;
            }

            Vehiculo vehiculo = vehiculoRepositorio.BuscarPlaca(placa);
            if (string.IsNullOrWhiteSpace(cedulaCliente) || vehiculo == null ||
                !string.Equals(vehiculo.Cliente?.Cedula, cedulaCliente, StringComparison.Ordinal))
            {
                mensaje = "Ese vehículo ya no está asociado a tu cuenta.";
                return null;
            }

            Servicio servicio = articuloRepositorio.BuscarId(servicioId) as Servicio;
            if (servicio == null || servicio.Duracion < 1)
            {
                mensaje = "Ese servicio ya no está disponible para agendar.";
                return null;
            }

            TimeSpan duracion = TimeSpan.FromMinutes(servicio.Duracion);
            List<Agenda> cruces = repositorio.Consultar()
                .Where(cita => cita.Estado != "CANCELADA" && SeCruzaCon(cita, fecha, duracion)).ToList();
            if (cruces.Any(cita => cita.Vehiculo.Placa == placa))
            {
                mensaje = "Tu vehículo ya tiene una cita que se cruza con ese horario.";
                puedeCambiarFecha = true;
                return null;
            }

            var ocupados = new HashSet<string>(cruces.Select(cita => cita.Empleado.Cedula), StringComparer.Ordinal);
            Empleado empleado = empleadoRepositorio.Consultar()
                .FirstOrDefault(candidato => candidato.Activo && !ocupados.Contains(candidato.Cedula));
            if (empleado == null)
            {
                mensaje = "No hay personal disponible para ese horario.";
                puedeCambiarFecha = true;
                return null;
            }

            var agenda = new Agenda
            {
                Fecha = fecha,
                Estado = "PENDIENTE",
                Vehiculo = vehiculo,
                Empleado = empleado,
                ArticuloServicio = servicio
            };
            try
            {
                repositorio.Guardar(agenda);
                return agenda;
            }
            catch (OracleException ex) when (ex.Number == 20007)
            {
                mensaje = "El horario acaba de dejar de estar disponible.";
                puedeCambiarFecha = true;
                return null;
            }
        }

        public string Modificar(int agendaId, DateTime fecha, string comentario, string estado, string placa, string cedulaEmpleado, int servicioId)
        {
            return GuardarOActualizar(agendaId, fecha, comentario, estado, placa, cedulaEmpleado, servicioId);
        }

        private string GuardarOActualizar(int agendaId, DateTime fecha, string comentario, string estado, string placa, string cedulaEmpleado, int servicioId)
        {
            try
            {
                SesionActual.VerificarEmpleado();
                fecha = new DateTime(fecha.Year, fecha.Month, fecha.Day, fecha.Hour, fecha.Minute, 0);
                Agenda actual = agendaId > 0 ? repositorio.BuscarId(agendaId) : null;
                if (agendaId > 0 && actual == null) return "No se encontró la cita seleccionada.";
                if (fecha < DateTime.Now.AddMinutes(-1) || fecha > DateTime.Now.AddYears(5))
                    return "Selecciona una fecha y hora válida, posterior al momento actual.";
                if (!string.IsNullOrWhiteSpace(comentario) && (comentario != comentario.Trim() || comentario.Length > 200 || comentario.Any(char.IsControl)))
                    return "La observación admite hasta 200 caracteres y no debe tener espacios sobrantes ni controles.";
                string estadoNormalizado = NormalizarEstado(estado);
                if (estadoNormalizado == null) return "El estado debe ser PENDIENTE, EN PROCESO, COMPLETADA o CANCELADA.";
                if (string.IsNullOrWhiteSpace(placa) || string.IsNullOrWhiteSpace(cedulaEmpleado) || servicioId <= 0)
                    return "Selecciona un vehículo, un empleado y un servicio.";

                Vehiculo vehiculo = vehiculoRepositorio.BuscarPlaca(placa.Trim());
                Empleado empleado = empleadoRepositorio.BuscarCedula(cedulaEmpleado.Trim());
                Servicio servicio = articuloRepositorio.BuscarId(servicioId) as Servicio;
                if (vehiculo == null) return "El vehículo seleccionado ya no existe.";
                if (!SesionActual.EmpleadoValido(empleado)) return "El empleado seleccionado debe estar activo y tener un cargo válido.";
                if (servicio == null) return "El artículo seleccionado no es un servicio válido.";

                // La consulta sin duración verifica la disponibilidad en el minuto de inicio.
                // También se revisa el intervalo real según la duración del servicio.
                bool disponible = repositorio.EmpleadoDisponible(empleado.Cedula, fecha);
                List<Agenda> citas = repositorio.Consultar();
                TimeSpan duracionNueva = TimeSpan.FromMinutes(Math.Max(1, servicio.Duracion));
                bool empleadoOcupado = citas.Any(a => a.AgendaID != agendaId && a.Estado != "CANCELADA" &&
                    a.Empleado.Cedula == empleado.Cedula && SeCruzaCon(a, fecha, duracionNueva));
                if (estadoNormalizado != "CANCELADA" && (empleadoOcupado || (!disponible && actual == null && citas.Any(a => a.Estado != "CANCELADA" &&
                    a.Empleado.Cedula == empleado.Cedula && a.Fecha == fecha))))
                    return "El empleado ya tiene una cita que se cruza con ese horario. Elige otro horario o empleado.";

                bool vehiculoOcupado = citas.Any(a => a.AgendaID != agendaId && a.Estado != "CANCELADA" &&
                    a.Vehiculo.Placa == vehiculo.Placa && SeCruzaCon(a, fecha, duracionNueva));
                if (estadoNormalizado != "CANCELADA" && vehiculoOcupado) return "El vehículo ya tiene una cita a esa fecha y hora.";

                var agenda = new Agenda
                {
                    AgendaID = agendaId,
                    Fecha = fecha,
                    Comentario = string.IsNullOrWhiteSpace(comentario) ? null : comentario.Trim(),
                    Estado = estadoNormalizado,
                    Vehiculo = vehiculo,
                    Empleado = empleado,
                    ArticuloServicio = servicio
                };
                if (actual == null)
                {
                    repositorio.Guardar(agenda);
                    return "Se registró la cita número " + agenda.AgendaID + ".";
                }
                repositorio.Modificar(agenda);
                return "La cita se modificó correctamente.";
            }
            catch (Exception ex)
            {
                return "No se pudo guardar la cita: " + ex.Message;
            }
        }

        public string CambiarEstado(int agendaId, string estado)
        {
            try
            {
                SesionActual.VerificarEmpleado();
                Agenda agenda = repositorio.BuscarId(agendaId);
                if (agenda == null) return "No se encontró la cita.";
                string normalizado = NormalizarEstado(estado);
                if (normalizado == null) return "Selecciona un estado válido.";
                agenda.Estado = normalizado;
                repositorio.CambiarEstado(agendaId, normalizado);
                return "El estado de la cita se actualizó.";
            }
            catch (Exception ex) { return "No se pudo actualizar el estado: " + ex.Message; }
        }

        private static string NormalizarEstado(string estado)
        {
            if (string.IsNullOrWhiteSpace(estado)) return null;
            string[] estados = { "PENDIENTE", "EN PROCESO", "COMPLETADA", "CANCELADA" };
            return estados.FirstOrDefault(e => string.Equals(e, estado.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static bool SeCruzaCon(Agenda cita, DateTime inicio, TimeSpan duracion)
        {
            var servicio = cita.ArticuloServicio as Servicio;
            int minutos = Math.Max(1, servicio?.Duracion ?? 1);
            return cita.Fecha < inicio.Add(duracion) && inicio < cita.Fecha.AddMinutes(minutos);
        }


        public Agenda BuscarId(int agendaId)
        {
            SesionActual.VerificarEmpleado();
            return repositorio.BuscarId(agendaId);
        }

        public List<Agenda> Consultar()
        {
            SesionActual.VerificarEmpleado();
            return repositorio.Consultar();
        }

        public string Eliminar(int agendaId)
        {
            try
            {
                SesionActual.ExigirAdministrador();
                Agenda agenda = BuscarId(agendaId);

                if (agenda == null)
                {
                    return "No se encontro la agenda ...";
                }

                repositorio.Eliminar(agenda);

                return "La agenda se elimino correctamente ...";
            }
            catch (Exception ex)
            {
                return $"Ocurrio un error al eliminar: {ex.Message}";
            }
        }
    }
}
