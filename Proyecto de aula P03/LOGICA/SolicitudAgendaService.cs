using DATOS;
using ENTIDADES;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace LOGICA
{
    public sealed class SolicitudAgendaService
    {
        private readonly SolicitudAgendaRepository repositorio = new SolicitudAgendaRepository();
        public static DateTime AhoraColombia => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
            TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time"));

        private static string Dias => Environment.GetEnvironmentVariable("TALLER_AGENDA_DIAS") ??
            ConfigurationManager.AppSettings["Agenda.DiasApertura"];
        public static bool Habilitado => !string.IsNullOrWhiteSpace(Dias);

        public static void ValidarHorario(DateTime fecha, int minutos, DateTime ahora, string dias)
        {
            int dia = fecha.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)fecha.DayOfWeek;
            if (!(dias ?? "").Split(',').Any(d => d.Trim() == dia.ToString()))
                throw new ArgumentException("El taller no recibe solicitudes para ese día.");
            if (fecha <= ahora || fecha.Second != 0 || minutos <= 0 ||
                fecha.TimeOfDay < TimeSpan.FromHours(6) || fecha.TimeOfDay.TotalMinutes + minutos > 1080)
                throw new ArgumentException("Elige una hora futura en la que el servicio completo quepa entre las 06:00 y las 18:00 (Colombia).");
        }

        public void Solicitar(long chat, string id, string placa, int servicioId, DateTime fecha)
        {
            if (!Guid.TryParseExact(id, "N", out _)) throw new ArgumentException("Abre una solicitud nueva.");
            var cliente = new ClienteRepository().BuscarPorTelegramChatId(chat);
            if (cliente == null) throw new UnauthorizedAccessException("Vincula tu cuenta por correo para solicitar una cita.");
            repositorio.Guardar(new SolicitudAgenda
            {
                Id = id, Cedula = cliente.Cedula, Placa = placa, ServicioId = servicioId, Fecha = fecha
            }, chat, minutos => ValidarHora(fecha, minutos));
        }

        public List<SolicitudAgenda> ConsultarCliente(long chat) => repositorio.Consultar(chat);

        public List<SolicitudAgenda> ConsultarBandeja()
        {
            SesionActual.ExigirAdministrador();
            return repositorio.Consultar();
        }

        public List<Empleado> ConsultarDisponibles(SolicitudAgenda solicitud, DateTime fecha)
        {
            SesionActual.ExigirAdministrador();
            var servicio = new ArticuloRepository().BuscarId(solicitud.ServicioId) as Servicio;
            if (servicio == null) throw new InvalidOperationException("El servicio ya no está disponible.");
            int duracion = servicio.Duracion;
            ValidarHora(fecha, duracion);
            var cruces = new AgendaRepository().Consultar()
                .Where(a => a.Estado != "CANCELADA" && (a.Fecha == DateTime.MinValue ||
                    (a.Fecha < fecha.AddMinutes(duracion) &&
                    fecha < a.Fecha.AddMinutes(Math.Max(1, (a.ArticuloServicio as Servicio)?.Duracion ?? 1))))).ToList();
            if (cruces.Any(a => a.Vehiculo?.Placa == solicitud.Placa)) return new List<Empleado>();
            return new EmpleadoRepository().ConsultarParaAsignacion()
                .Where(e => !cruces.Any(a => a.Empleado?.Cedula == e.Cedula)).ToList();
        }

        public void Atender(SolicitudAgenda s, string accion, string tecnico = null, DateTime? alternativa = null)
        {
            SesionActual.ExigirAdministrador();
            if (accion != "CONFIRMAR" && accion != "PROPONER" && accion != "CERRAR")
                throw new ArgumentException("Acción inválida.");
            if (accion == "PROPONER" && !alternativa.HasValue) throw new ArgumentException("Indica el horario alternativo.");
            repositorio.Resolver(s.Id, s.Version, null, accion, tecnico, alternativa, ValidarHora);
        }

        public void Responder(long chat, string id, int version, bool aceptar) =>
            repositorio.Resolver(id, version, chat, aceptar ? "ACEPTAR" : "RECHAZAR", null, null, ValidarHora);

        public void ReintentarAviso(SolicitudAgenda s)
        {
            SesionActual.ExigirAdministrador();
            repositorio.CambiarAviso(s.Id, s.Version, "FALLO", "PENDIENTE");
        }

        public List<SolicitudAgenda> ConsultarAvisos() => repositorio.Consultar(avisos: true);
        public void RegistrarAviso(SolicitudAgenda s, bool enviado) =>
            repositorio.CambiarAviso(s.Id, s.Version, "PENDIENTE", enviado ? "ENVIADO" : "FALLO");

        public static void ValidarHora(DateTime fecha, int minutos) => ValidarHorario(fecha, minutos, AhoraColombia, Dias);
    }
}
