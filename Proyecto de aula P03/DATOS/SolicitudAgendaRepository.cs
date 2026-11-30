using ENTIDADES;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;

namespace DATOS
{
    public sealed class SolicitudAgendaRepository : ManejadorConexion
    {
        private const string Select = @"SELECT S.ID, TRIM(S.CEDULA), S.PLACA, S.SERVICIO, S.FECHA, S.ESTADO,
            S.ALTERNATIVA, TRIM(S.TECNICO), S.VERSION, S.AVISO, C.TELEGRAM_CHAT_ID,
            A.NOMBRE, A.DURACION, TRIM(P.PRIMER_NOMBRE || ' ' || P.PRIMER_APELLIDO)
            FROM TALLER.SOLICITUD_AGENDA S JOIN TALLER.CLIENTE C ON C.CEDULA=S.CEDULA
            JOIN TALLER.PERSONA P ON P.CEDULA=S.CEDULA LEFT JOIN TALLER.ARTICULO A ON A.ARTICULOID=S.SERVICIO";

        public List<SolicitudAgenda> Consultar(long? chat = null, bool avisos = false)
        {
            using (var cn = ObtenerConexion())
            using (var cmd = Comando(cn, null, Select +
                (avisos ? " WHERE S.AVISO='PENDIENTE'" : chat.HasValue
                    ? " WHERE C.TELEGRAM_CHAT_ID=:chat AND S.ESTADO<>'CONFIRMADA'" : "") + " ORDER BY S.FECHA,S.ID"))
            {
                if (chat.HasValue && !avisos) Parametro(cmd, "chat", OracleDbType.Int64, chat.Value);
                cn.Open();
                var lista = new List<SolicitudAgenda>();
                using (var r = cmd.ExecuteReader()) while (r.Read()) lista.Add(Mapear(r));
                return lista;
            }
        }

        public void Guardar(SolicitudAgenda s, long chat, Action<int> validarHorario)
        {
            using (var cn = ObtenerConexion())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    VerificarVehiculo(cn, tx, s, chat);
                    validarHorario(ObtenerDuracion(cn, tx, s.ServicioId));
                    using (var cmd = Comando(cn, tx, @"INSERT INTO TALLER.SOLICITUD_AGENDA
                        (ID,CEDULA,PLACA,SERVICIO,FECHA) VALUES (:id,:cedula,:placa,:servicio,:fecha)"))
                    {
                        Parametro(cmd, "id", OracleDbType.Varchar2, s.Id);
                        Parametro(cmd, "cedula", OracleDbType.Char, s.Cedula, 10);
                        Parametro(cmd, "placa", OracleDbType.Varchar2, s.Placa);
                        Parametro(cmd, "servicio", OracleDbType.Int32, s.ServicioId);
                        Parametro(cmd, "fecha", OracleDbType.Date, s.Fecha);
                        try { cmd.ExecuteNonQuery(); }
                        catch (OracleException ex) when (ex.Number == 1)
                        { throw new InvalidOperationException("Esta solicitud ya se recibió.", ex); }
                    }
                    tx.Commit();
                }
            }
        }

        public void Resolver(string id, int version, long? chat, string accion, string tecnico, DateTime? fecha,
            Action<DateTime, int> validarHorario)
        {
            using (var cn = ObtenerConexion())
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    using (var cmd = Comando(cn, tx, "SELECT ID FROM TALLER.SOLICITUD_AGENDA WHERE ID=:id FOR UPDATE"))
                    {
                        Parametro(cmd, "id", OracleDbType.Varchar2, id);
                        if (cmd.ExecuteScalar() == null) throw new InvalidOperationException("Solicitud no disponible.");
                    }
                    SolicitudAgenda s;
                    using (var cmd = Comando(cn, tx, Select + " WHERE S.ID=:id"))
                    {
                        Parametro(cmd, "id", OracleDbType.Varchar2, id);
                        using (var r = cmd.ExecuteReader())
                            s = r.Read() ? Mapear(r) : throw new InvalidOperationException("Solicitud no disponible.");
                    }
                    if (s.Version != version || s.Estado == "CONFIRMADA" || s.Estado == "CERRADA" ||
                        (chat.HasValue && (s.Chat != chat || s.Estado != "PROPUESTA")))
                        throw new InvalidOperationException("La solicitud cambió o la propuesta ya no está vigente.");

                    if (chat.HasValue && accion == "RECHAZAR")
                    {
                        using (var cmd = Comando(cn, tx, @"SELECT CEDULA FROM TALLER.CLIENTE
                            WHERE CEDULA=:cedula AND TELEGRAM_CHAT_ID=:chat FOR UPDATE"))
                        {
                            Parametro(cmd, "cedula", OracleDbType.Char, s.Cedula, 10);
                            Parametro(cmd, "chat", OracleDbType.Int64, chat.Value);
                            if (cmd.ExecuteScalar() == null) throw new InvalidOperationException("El vínculo ya no está vigente.");
                        }
                    }

                    int? cita = null;
                    bool aceptar = accion == "ACEPTAR";
                    bool confirmar = aceptar || accion == "CONFIRMAR";
                    if (confirmar || accion == "PROPONER")
                    {
                        AgendaRepository.BloquearAgenda(cn, tx);
                        VerificarVehiculo(cn, tx, s, chat);
                        tecnico = aceptar ? s.Tecnico : tecnico;
                        fecha = aceptar ? s.Alternativa : confirmar ? s.Fecha : fecha;
                        if (!fecha.HasValue) throw new InvalidOperationException("Indica una fecha para la operación.");
                        int duracion = ObtenerDuracion(cn, tx, s.ServicioId);
                        validarHorario(fecha.Value, duracion);
                        VerificarTecnico(cn, tx, tecnico);
                        VerificarCupo(cn, tx, s.Placa, tecnico, fecha.Value, duracion);
                        if (confirmar)
                        {
                            var agenda = new Agenda { Fecha = fecha.Value, Estado = "PENDIENTE",
                                Vehiculo = new Vehiculo { Placa = s.Placa }, Empleado = new Empleado { Cedula = tecnico },
                                ArticuloServicio = new Servicio { ArticuloId = s.ServicioId } };
                            try { AgendaRepository.GuardarEnTransaccion(agenda, cn, tx); }
                            catch (OracleException ex) when (ex.Number == 20007)
                            { throw new InvalidOperationException("El técnico o el vehículo ya tiene una cita en ese intervalo. El taller puede proponer otro horario.", ex); }
                            cita = agenda.AgendaID;
                        }
                    }
                    string estado = confirmar ? "CONFIRMADA" : accion == "PROPONER" ? "PROPUESTA" :
                        accion == "RECHAZAR" ? "RECHAZADA" : "CERRADA";
                    using (var cmd = Comando(cn, tx, @"UPDATE TALLER.SOLICITUD_AGENDA SET ESTADO=:estado,
                        ALTERNATIVA=:fecha, TECNICO=:tecnico, AGENDA_ID=:agenda, VERSION=VERSION+1, AVISO=:aviso WHERE ID=:id"))
                    {
                        Parametro(cmd, "estado", OracleDbType.Varchar2, estado);
                        Parametro(cmd, "fecha", OracleDbType.Date, fecha);
                        Parametro(cmd, "tecnico", OracleDbType.Char, tecnico, 10);
                        Parametro(cmd, "agenda", OracleDbType.Int32, cita);
                        Parametro(cmd, "aviso", OracleDbType.Varchar2, accion == "RECHAZAR" ? null : "PENDIENTE");
                        Parametro(cmd, "id", OracleDbType.Varchar2, id);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
            }
        }

        public void CambiarAviso(string id, int version, string anterior, string nuevo)
        {
            using (var cn = ObtenerConexion())
            using (var cmd = Comando(cn, null, @"UPDATE TALLER.SOLICITUD_AGENDA SET AVISO=:nuevo
                WHERE ID=:id AND VERSION=:version AND AVISO=:anterior"))
            {
                Parametro(cmd, "nuevo", OracleDbType.Varchar2, nuevo);
                Parametro(cmd, "id", OracleDbType.Varchar2, id);
                Parametro(cmd, "version", OracleDbType.Int32, version);
                Parametro(cmd, "anterior", OracleDbType.Varchar2, anterior);
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    cmd.Transaction = tx;
                    cmd.ExecuteNonQuery();
                    tx.Commit();
                }
            }
        }

        private static void VerificarVehiculo(OracleConnection cn, OracleTransaction tx, SolicitudAgenda s, long? chat)
        {
            using (var cmd = Comando(cn, tx, @"SELECT V.PLACA FROM TALLER.VEHICULO V JOIN TALLER.CLIENTE C
                ON C.CEDULA=V.CLIENTE_CEDULA WHERE V.PLACA=:placa AND C.CEDULA=:cedula
                AND (:chat IS NULL OR C.TELEGRAM_CHAT_ID=:chat) FOR UPDATE OF V.CLIENTE_CEDULA,C.TELEGRAM_CHAT_ID"))
            {
                Parametro(cmd, "placa", OracleDbType.Varchar2, s.Placa);
                Parametro(cmd, "cedula", OracleDbType.Char, s.Cedula, 10);
                Parametro(cmd, "chat", OracleDbType.Int64, chat);
                if (cmd.ExecuteScalar() == null) throw new InvalidOperationException("El vehículo o el vínculo ya no corresponde al cliente.");
            }
        }

        private static int ObtenerDuracion(OracleConnection cn, OracleTransaction tx, int servicio)
        {
            using (var cmd = Comando(cn, tx, @"SELECT A.DURACION FROM TALLER.ARTICULO A JOIN TALLER.TIPO_ARTICULO T
                ON T.TIPO_ARTICULO_ID=A.TIPO_ARTICULO_ID WHERE A.ARTICULOID=:id AND UPPER(TRIM(T.NOMBRE))='SERVICIO'
                AND A.DURACION>0 FOR UPDATE OF A.DURACION"))
            {
                Parametro(cmd, "id", OracleDbType.Int32, servicio);
                object valor = cmd.ExecuteScalar();
                if (valor == null) throw new InvalidOperationException("El servicio ya no está disponible.");
                return Convert.ToInt32(valor);
            }
        }

        private static void VerificarCupo(OracleConnection cn, OracleTransaction tx, string placa, string tecnico, DateTime fecha, int duracion)
        {
            using (var cmd = Comando(cn, tx, @"SELECT COUNT(*) FROM TALLER.AGENDA A
                LEFT JOIN TALLER.ARTICULO S ON S.ARTICULOID=A.ARTICULO_ARTICULOID
                WHERE NVL(UPPER(TRIM(A.ESTADO)), 'PENDIENTE') <> 'CANCELADA'
                AND (A.VEHICULO_PLACA=:placa OR A.EMPLEADO_CEDULA=:tecnico)
                AND (A.FECHA IS NULL OR (A.FECHA < :fin AND :fecha < A.FECHA + GREATEST(NVL(S.DURACION,1),1)/1440))"))
            {
                Parametro(cmd, "placa", OracleDbType.Varchar2, placa);
                Parametro(cmd, "tecnico", OracleDbType.Char, tecnico, 10);
                Parametro(cmd, "fecha", OracleDbType.Date, fecha);
                Parametro(cmd, "fin", OracleDbType.Date, fecha.AddMinutes(duracion));
                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("El técnico o el vehículo ya tiene una cita en ese intervalo. Elige otro horario.");
            }
        }

        private static void VerificarTecnico(OracleConnection cn, OracleTransaction tx, string tecnico)
        {
            using (var cmd = Comando(cn, tx, @"SELECT E.CEDULA FROM TALLER.EMPLEADO E JOIN TALLER.CARGO C
                ON C.CARGOID=E.CARGO_CARGOID WHERE E.CEDULA=:cedula AND E.ACTIVO='S' AND TRIM(C.NOMBRECARGO) IS NOT NULL
                FOR UPDATE OF E.ACTIVO,C.NOMBRECARGO"))
            {
                Parametro(cmd, "cedula", OracleDbType.Char, tecnico, 10);
                if (cmd.ExecuteScalar() == null) throw new InvalidOperationException("Selecciona un empleado activo con cargo válido.");
            }
        }

        private static OracleCommand Comando(OracleConnection cn, OracleTransaction tx, string sql) =>
            new OracleCommand(sql, cn) { BindByName = true, Transaction = tx };

        private static void Parametro(OracleCommand cmd, string nombre, OracleDbType tipo, object valor, int tamano = 0)
        {
            var p = cmd.Parameters.Add(nombre, tipo);
            if (tamano > 0) p.Size = tamano;
            p.Value = valor ?? DBNull.Value;
        }

        private static SolicitudAgenda Mapear(OracleDataReader r) => new SolicitudAgenda
        {
            Id = r.GetString(0), Cedula = r.GetString(1), Placa = r.GetString(2), ServicioId = r.GetInt32(3),
            Fecha = r.GetDateTime(4), Estado = r.GetString(5), Alternativa = r.IsDBNull(6) ? (DateTime?)null : r.GetDateTime(6),
            Tecnico = r.IsDBNull(7) ? null : r.GetString(7), Version = r.GetInt32(8), Aviso = r.IsDBNull(9) ? null : r.GetString(9),
            Chat = r.IsDBNull(10) ? (long?)null : r.GetInt64(10), Servicio = r.IsDBNull(11) ? "Servicio retirado" : r.GetString(11),
            Duracion = r.IsDBNull(12) ? 0 : r.GetInt32(12), Cliente = r.GetString(13)
        };
    }
}
