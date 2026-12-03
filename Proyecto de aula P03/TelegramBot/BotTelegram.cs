using DATOS;
using ENTIDADES;
using LOGICA;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace TelegramBot
{
    /// <summary>Adaptador de Telegram; las consultas y reglas se resuelven en LOGICA.</summary>
    public sealed class BotTelegram
    {
        private readonly TelegramBotClient cliente;
        private readonly VinculacionTelegramService vinculacion;
        private readonly AgendamientoTelegram agendamiento;
        private const string PrefijoPlacaMantenimiento = "mantenimiento_placa:";
        // Guarda en qué paso está cada chat: cédula o código.
        private readonly List<Conversacion> conversaciones = new List<Conversacion>();
        private readonly object candadoConversaciones = new object();
        private readonly Dictionary<long, ConfirmacionDesvinculacion> desvinculaciones =
            new Dictionary<long, ConfirmacionDesvinculacion>();
        private const string PrefijoConfirmarDesvinculacion = "desvincular:";

        public BotTelegram(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("El token de Telegram es obligatorio.", "token");

            var clientes = new ClienteRepository();
            var articulos = new ArticuloRepository();
            vinculacion = new VinculacionTelegramService(clientes, new Email());
            var agendaService = new AgendaService(new AgendaRepository(), clientes, new VehiculoRepository(),
                new EmpleadoRepository(), articulos);
            agendamiento = new AgendamientoTelegram(vinculacion.BuscarClienteVinculado,
                vinculacion.ConsultarVehiculosVinculados, CatalogoSolicitud,
                agendaService.AgendarCliente);
            cliente = new TelegramBotClient(token);
        }

        public void Iniciar(CancellationToken cancellationToken)
        {
            var opciones = new ReceiverOptions
            {
                AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery }
            };

            cliente.StartReceiving(ProcesarActualizacionAsync, ProcesarErrorAsync, opciones, cancellationToken);
            if (SolicitudAgendaService.Habilitado) _ = Task.Run(() => EnviarAvisosAgenda(cancellationToken), cancellationToken);
        }

        private async Task ProcesarActualizacionAsync(ITelegramBotClient bot, Update actualizacion, CancellationToken cancellationToken)
        {
            if (actualizacion.Type == UpdateType.Message && actualizacion.Message != null)
            {
                Message mensaje = actualizacion.Message;
                string texto = mensaje.Text;
                if (string.IsNullOrWhiteSpace(texto)) return;

                if (texto.StartsWith("/start", StringComparison.OrdinalIgnoreCase) ||
                    texto.StartsWith("/menu", StringComparison.OrdinalIgnoreCase))
                {
                    bool habiaVinculacion = BuscarConversacion(mensaje.Chat.Id) != null;
                    bool citaCancelada = CancelarVinculacion(mensaje.Chat.Id);
                    await bot.SendMessage(mensaje.Chat.Id,
                        citaCancelada ? "Agendamiento cancelado. Elige una opción para continuar." : habiaVinculacion
                            ? "La vinculación pendiente se canceló. Elige una opción o escribe /vincular para empezar de nuevo."
                            : "¡Hola! 👋 Soy el asistente de GOT-AUTO. ¿Qué quieres hacer?",
                        replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
                    return;
                }

                if (texto.StartsWith("/cancelar", StringComparison.OrdinalIgnoreCase))
                {
                    bool citaCancelada = CancelarVinculacion(mensaje.Chat.Id);
                    await bot.SendMessage(mensaje.Chat.Id, citaCancelada ? "Agendamiento cancelado." :
                        "Vinculación cancelada. Puedes volver a empezar cuando quieras.",
                        replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
                    return;
                }

                if (texto.StartsWith("/vincular", StringComparison.OrdinalIgnoreCase))
                {
                    if (!EsChatPrivado(mensaje))
                    {
                        await PedirChatPrivado(bot, mensaje.Chat.Id, cancellationToken);
                        return;
                    }

                    CancelarVinculacion(mensaje.Chat.Id);
                    GuardarConversacion(mensaje.Chat.Id, new PasoConversacion { Paso = Paso.EsperandoCedula });
                    await bot.SendMessage(mensaje.Chat.Id,
                        "Escribe tu número de cédula para iniciar la vinculación. Envíalo solo en este chat privado.",
                        replyMarkup: CrearBotonCancelar(),
                        cancellationToken: cancellationToken);
                    return;
                }

                if (!SolicitudAgendaService.Habilitado && EsChatPrivado(mensaje) &&
                    await agendamiento.ProcesarTexto(bot, mensaje.Chat.Id, texto, cancellationToken))
                    return;

                PasoConversacion estado;
                estado = BuscarConversacion(mensaje.Chat.Id);
                if (!EsChatPrivado(mensaje) && estado != null)
                {
                    await PedirChatPrivado(bot, mensaje.Chat.Id, cancellationToken);
                    return;
                }

                if (estado != null)
                {
                    if (estado.Paso == Paso.EsperandoHorario)
                    {
                        await PrepararHorario(bot, mensaje.Chat.Id, texto, estado, cancellationToken);
                        return;
                    }
                    if (estado.Paso == Paso.EsperandoCedula)
                    {
                        ActualizarPaso(mensaje.Chat.Id, Paso.EsperandoCodigo);
                        string respuesta = vinculacion.SolicitarCodigo(texto, mensaje.Chat.Id);
                        await bot.SendMessage(mensaje.Chat.Id, respuesta, replyMarkup: CrearBotonCancelar(),
                            cancellationToken: cancellationToken);
                        return;
                    }

                    if (estado.Paso == Paso.RevisandoSolicitud)
                    {
                        await bot.SendMessage(mensaje.Chat.Id, "Usa Enviar solicitud, Volver o Cancelar en el resumen.",
                            cancellationToken: cancellationToken);
                        return;
                    }
                    bool vinculado;
                    string resultado = vinculacion.ConfirmarCodigo(mensaje.Chat.Id, texto, out vinculado);
                    bool permiteReintento = !vinculado && vinculacion.HaySolicitudPendiente(mensaje.Chat.Id);
                    if (!permiteReintento)
                        EliminarConversacion(mensaje.Chat.Id);
                    await bot.SendMessage(mensaje.Chat.Id, resultado,
                        replyMarkup: permiteReintento ? CrearBotonCancelar() : CrearMenu(),
                        cancellationToken: cancellationToken);

                    if (vinculado && estado.Accion != null)
                        await MostrarConsulta(bot, mensaje.Chat.Id, estado.Accion.Value, cancellationToken);
                    if (vinculado && estado.ServicioId > 0)
                        await ProcesarSolicitud(bot, mensaje.Chat.Id, new[] { "sa", "servicio",
                            estado.ServicioId.ToString(CultureInfo.InvariantCulture) }, cancellationToken);
                    return;
                }

                await bot.SendMessage(mensaje.Chat.Id,
                    "Escribe /start para ver las opciones. Si tenías una vinculación pendiente, vuelve a iniciarla con /vincular.",
                    cancellationToken: cancellationToken);
                return;
            }

            if (actualizacion.Type != UpdateType.CallbackQuery || actualizacion.CallbackQuery == null)
                return;

            CallbackQuery callback = actualizacion.CallbackQuery;
            await bot.AnswerCallbackQuery(callback.Id, cancellationToken: cancellationToken);
            if (callback.Message == null) return;

            if (AgendamientoTelegram.EsBotonDeAgenda(callback.Data))
            {
                if (!EsChatPrivado(callback.Message))
                    await PedirChatPrivado(bot, callback.Message.Chat.Id, cancellationToken);
                else if (SolicitudAgendaService.Habilitado)
                    await bot.SendMessage(callback.Message.Chat.Id, "Elige Solicitar cita en el menú para continuar.",
                        replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
                else
                    await agendamiento.ProcesarBoton(bot, callback.Message.Chat.Id, callback.Data, cancellationToken);
                return;
            }

            if (callback.Data?.StartsWith("sa:", StringComparison.Ordinal) == true)
            {
                if (!EsChatPrivado(callback.Message))
                    await PedirChatPrivado(bot, callback.Message.Chat.Id, cancellationToken);
                else
                    await ProcesarSolicitud(bot, callback.Message.Chat.Id, callback.Data.Split(':'), cancellationToken);
                return;
            }

            if (callback.Data == "cancelar_vinculacion")
            {
                CancelarVinculacion(callback.Message.Chat.Id);
                await bot.SendMessage(callback.Message.Chat.Id,
                    "Vinculación cancelada. Puedes volver a empezar cuando quieras.",
                    replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
                return;
            }

            if (callback.Data == "servicios")
            {
                CancelarVinculacion(callback.Message.Chat.Id);
                await EnviarLineas(bot, callback.Message.Chat.Id, ConsultarServicios(), CrearBotonVolverMenu(), cancellationToken);
                if (SolicitudAgendaService.Habilitado)
                    await MostrarServiciosSolicitud(bot, callback.Message.Chat.Id, cancellationToken);
                return;
            }

            if (callback.Data == "menu_principal")
            {
                CancelarVinculacion(callback.Message.Chat.Id);
                await bot.SendMessage(callback.Message.Chat.Id, "¿Qué necesitas consultar?",
                    replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
                return;
            }

            bool confirmaDesvinculacion = callback.Data?.StartsWith(PrefijoConfirmarDesvinculacion, StringComparison.Ordinal) == true;
            if (callback.Data == "desvincular" || confirmaDesvinculacion)
            {
                if (!EsChatPrivado(callback.Message))
                    await PedirChatPrivado(bot, callback.Message.Chat.Id, cancellationToken);
                else
                    await GestionarDesvinculacion(bot, callback.Message.Chat.Id,
                        confirmaDesvinculacion ? callback.Data.Substring(PrefijoConfirmarDesvinculacion.Length) : null, cancellationToken);
                return;
            }

            string placaMantenimiento = callback.Data?.StartsWith(PrefijoPlacaMantenimiento, StringComparison.Ordinal) == true
                ? callback.Data.Substring(PrefijoPlacaMantenimiento.Length) : null;
            AccionConsulta? accion = callback.Data == "citas" ? AccionConsulta.Citas :
                callback.Data == "citas_historial" ? AccionConsulta.HistorialCitas :
                callback.Data == "mantenimientos" || placaMantenimiento != null ? AccionConsulta.Mantenimientos :
                callback.Data == "vehiculos" ? AccionConsulta.Vehiculos :
                callback.Data == "agendar" ? AccionConsulta.Agendar : (AccionConsulta?)null;
            if (accion == null)
            {
                await bot.SendMessage(callback.Message.Chat.Id,
                    "No reconocí esa opción. Escribe /start para abrir el menú.", cancellationToken: cancellationToken);
                return;
            }

            if (callback.Message.Chat.Type != ChatType.Private)
            {
                await PedirChatPrivado(bot, callback.Message.Chat.Id, cancellationToken);
                return;
            }

            CancelarVinculacion(callback.Message.Chat.Id);
            if (accion == AccionConsulta.Agendar && SolicitudAgendaService.Habilitado)
            {
                await MostrarServiciosSolicitud(bot, callback.Message.Chat.Id, cancellationToken);
                return;
            }

            if (placaMantenimiento != null)
            {
                await MostrarConsulta(bot, callback.Message.Chat.Id, AccionConsulta.Mantenimientos,
                    cancellationToken, placaMantenimiento);
                return;
            }

            try
            {
                Cliente clienteVinculado = vinculacion.BuscarClienteVinculado(callback.Message.Chat.Id);
                if (clienteVinculado != null)
                {
                    await MostrarConsulta(bot, callback.Message.Chat.Id, accion.Value, cancellationToken,
                        clienteVinculado: clienteVinculado);
                    return;
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("No se pudo verificar la vinculación: " + ex);
                await bot.SendMessage(callback.Message.Chat.Id,
                    "No pude consultar tus datos en este momento. Inténtalo más tarde.", cancellationToken: cancellationToken);
                return;
            }

            GuardarConversacion(callback.Message.Chat.Id, new PasoConversacion
            {
                Paso = Paso.EsperandoCedula,
                Accion = accion
            });
            await bot.SendMessage(callback.Message.Chat.Id,
                accion == AccionConsulta.Agendar
                    ? "Para agendar, vincula tu cuenta. Escribe tu número de cédula solo en este chat privado."
                    : "Para consultar tus datos, escribe tu número de cédula. Envíalo solo en este chat privado.",
                replyMarkup: CrearBotonCancelar(),
                cancellationToken: cancellationToken);
        }

        private async Task MostrarConsulta(ITelegramBotClient bot, long chatId,
            AccionConsulta accion, CancellationToken cancellationToken, string placaMantenimiento = null,
            Cliente clienteVinculado = null)
        {
            try
            {
                if (accion == AccionConsulta.Agendar)
                {
                    if (SolicitudAgendaService.Habilitado)
                    {
                        await MostrarServiciosSolicitud(bot, chatId, cancellationToken);
                        return;
                    }

                    Cliente titular = clienteVinculado ?? vinculacion.BuscarClienteVinculado(chatId);
                    if (titular != null)
                        await agendamiento.Iniciar(bot, chatId, titular, cancellationToken);
                    else
                        await bot.SendMessage(chatId, "Vincula tu cuenta para agendar una cita.",
                            replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
                    return;
                }

                if (accion == AccionConsulta.Mantenimientos)
                {
                    await EnviarMantenimientos(bot, chatId, placaMantenimiento, cancellationToken);
                    return;
                }

                if (accion == AccionConsulta.Vehiculos)
                {
                    var vehiculos = vinculacion.ConsultarVehiculosVinculados(chatId);
                    var lineas = new List<string> { "Tus vehículos:" };
                    if (vehiculos.Count == 0) lineas.Add("No encontramos vehículos asociados a tu cuenta.");
                    else lineas.AddRange(vehiculos.Select(v =>
                        "• " + v.Placa + " — " + (v.Marca ?? "") + " " + (v.Linea ?? "") + " (" + v.Modelo + ")"));
                    await EnviarLineas(bot, chatId, lineas, CrearBotonVolverMenu(), cancellationToken);
                    return;
                }

                var zonaTaller = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
                var ahora = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaTaller);
                var citas = VinculacionTelegramService.ClasificarCitas(vinculacion.ConsultarCitasVinculadas(chatId), ahora);
                await EnviarCitas(bot, chatId, citas, accion == AccionConsulta.HistorialCitas, cancellationToken);
                if (accion == AccionConsulta.Citas && SolicitudAgendaService.Habilitado)
                    await MostrarSolicitudes(bot, chatId, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("No se pudo consultar información del cliente en Telegram: " + ex);
                await bot.SendMessage(chatId,
                    accion == AccionConsulta.Agendar
                        ? "No pude iniciar el agendamiento. Inténtalo más tarde."
                        : "No pude consultar tus datos en este momento. Inténtalo más tarde.",
                    cancellationToken: cancellationToken);
            }
        }

        private async Task EnviarMantenimientos(ITelegramBotClient bot, long chatId, string placa, CancellationToken cancellationToken)
        {
            if (placa == null)
            {
                var vehiculos = vinculacion.ConsultarVehiculosVinculados(chatId);
                var opciones = vehiculos.OrderBy(v => v.Placa)
                    .Select(v => new[] { InlineKeyboardButton.WithCallbackData(v.Placa, PrefijoPlacaMantenimiento + v.Placa) }).ToList();
                opciones.Add(new[] { InlineKeyboardButton.WithCallbackData("← Volver al menú", "menu_principal") });
                string mensaje = vehiculos.Count == 0
                    ? "No tienes vehículos asociados a tu cuenta."
                    : "🔧 Mis mantenimientos\nElige la placa del vehículo.";
                await bot.SendMessage(chatId, mensaje, replyMarkup: new InlineKeyboardMarkup(opciones),
                    cancellationToken: cancellationToken);
                return;
            }

            var recordatorios = vinculacion.ConsultarMantenimientosVinculados(chatId, placa);
            var volver = new InlineKeyboardMarkup(InlineKeyboardButton.WithCallbackData("← Volver a mis vehículos", "mantenimientos"));
            if (recordatorios == null)
            {
                await bot.SendMessage(chatId, "Esta placa no está disponible para tu cuenta. Vuelve a elegir uno de tus vehículos.",
                    replyMarkup: volver, cancellationToken: cancellationToken);
                return;
            }

            var lineas = new List<string> { "🔧 Mantenimientos · " + placa.Trim().ToUpperInvariant() };
            if (recordatorios.Count == 0) lineas.Add("Este vehículo no tiene recordatorios de mantenimiento registrados.");
            else
            {
                foreach (var recordatorio in recordatorios)
                {
                    string fecha = recordatorio.Fecha == DateTime.MinValue ? "Sin fecha" :
                        recordatorio.Fecha.ToString("dd'/'MM'/'yyyy HH':'mm", CultureInfo.InvariantCulture);
                    string articulo = recordatorio.Articulo?.Nombre ?? "Sin artículo o servicio";
                    string estado = string.IsNullOrWhiteSpace(recordatorio.Estado) ? "Sin estado" : recordatorio.Estado.Trim();
                    lineas.Add($"• {fecha} — {articulo} — {estado}");
                }
            }
            await EnviarLineas(bot, chatId, lineas, volver, cancellationToken);
        }

        private static async Task EnviarCitas(ITelegramBotClient bot, long chatId,
            VinculacionTelegramService.CitasClasificadas citas, bool historial, CancellationToken cancellationToken)
        {
            var lineas = new List<string> { historial ? "📚 Historial de mis citas" : "📅 Mis citas" };
            var botones = new List<InlineKeyboardButton[]>();
            if (historial)
            {
                if (citas.Historial.Count == 0) lineas.Add("No tienes citas completadas ni canceladas.");
                else lineas.AddRange(citas.Historial.Select(FormatearCita));
                botones.Add(new[] { InlineKeyboardButton.WithCallbackData("← Volver a Mis citas", "citas") });
            }
            else
            {
                AgregarSeccionCitas(lineas, "🔧 EN PROCESO", citas.EnProceso);
                AgregarSeccionCitas(lineas, "🗓 Próximas · PENDIENTES", citas.Proximas);
                if (citas.Proximas.Count == 0) lineas.Add("\nNo tienes próximas citas pendientes.");
                AgregarSeccionCitas(lineas, "⚠️ Fecha pasada · siguen PENDIENTES", citas.PendientesPasadas);
                if (citas.Historial.Count > 0)
                    botones.Add(new[] { InlineKeyboardButton.WithCallbackData("📚 Ver historial", "citas_historial") });
            }

            botones.Add(new[] { BotonVolverMenu() });
            await EnviarLineas(bot, chatId, lineas, new InlineKeyboardMarkup(botones), cancellationToken);
        }

        private static async Task EnviarLineas(ITelegramBotClient bot, long chatId, List<string> lineas,
            InlineKeyboardMarkup boton, CancellationToken cancellationToken)
        {
            // Enviar por bloques de líneas para respetar el límite del mensaje de Telegram.
            var mensaje = new StringBuilder();
            foreach (string linea in lineas)
            {
                if (mensaje.Length + linea.Length + 1 > 4000)
                {
                    await bot.SendMessage(chatId, mensaje.ToString(), cancellationToken: cancellationToken);
                    mensaje.Clear();
                    mensaje.AppendLine(lineas[0]);
                }
                mensaje.AppendLine(linea);
            }
            await bot.SendMessage(chatId, mensaje.ToString(), replyMarkup: boton, cancellationToken: cancellationToken);
        }

        private static void AgregarSeccionCitas(List<string> lineas, string titulo, List<Agenda> citas)
        {
            if (citas.Count == 0) return;
            lineas.Add("\n" + titulo);
            lineas.AddRange(citas.Select(FormatearCita));
        }

        private static string FormatearCita(Agenda cita)
        {
            string fecha = cita.Fecha.ToString("dd'/'MM'/'yyyy HH':'mm", CultureInfo.InvariantCulture);
            return $"• {fecha} — {cita.Vehiculo?.Placa ?? "Sin placa"} — {cita.ArticuloServicio?.Nombre ?? "Servicio"} — {cita.Estado?.Trim()}";
        }

        private static List<Servicio> CatalogoSolicitud() =>
            new ArticuloService(new ArticuloRepository(), new ProveedorRepository()).ConsultarCatalogoPublico()
                .OrderBy(s => s.Nombre).ToList();

        private static async Task MostrarServiciosSolicitud(ITelegramBotClient bot, long chat,
            CancellationToken cancellationToken)
        {
            List<Servicio> catalogo;
            try
            {
                catalogo = CatalogoSolicitud().Where(servicio => servicio.Duracion > 0).ToList();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("No se pudieron consultar los servicios para agendar: " + ex);
                await bot.SendMessage(chat, "No pude consultar los servicios en este momento. Inténtalo más tarde.",
                    replyMarkup: CrearBotonVolverMenu(), cancellationToken: cancellationToken);
                return;
            }

            if (catalogo.Count == 0)
            {
                await bot.SendMessage(chat, "Por ahora no hay servicios disponibles para agendar.",
                    replyMarkup: CrearBotonVolverMenu(), cancellationToken: cancellationToken);
                return;
            }

            foreach (var lote in catalogo.Select((servicio, indice) => new { servicio, indice }).GroupBy(x => x.indice / 20))
            {
                var filas = lote.Select(x => new[] { InlineKeyboardButton.WithCallbackData(
                    "Solicitar cita · " + x.servicio.Nombre, "sa:servicio:" + x.servicio.ArticuloId) });
                await bot.SendMessage(chat, "Elige el servicio para solicitar una cita.",
                    replyMarkup: new InlineKeyboardMarkup(filas), cancellationToken: cancellationToken);
            }
        }

        private async Task ProcesarSolicitud(ITelegramBotClient bot, long chat, string[] datos, CancellationToken ct)
        {
            try
            {
                if (!SolicitudAgendaService.Habilitado) throw new InvalidOperationException("Las solicitudes por Telegram aún no están habilitadas.");
                if (datos.Length < 3) return;
                switch (datos[1])
                {
                    case "servicio":
                        int servicio = int.Parse(datos[2], CultureInfo.InvariantCulture);
                        CancelarVinculacion(chat);
                        if (vinculacion.BuscarClienteVinculado(chat) == null)
                        {
                            GuardarConversacion(chat, new PasoConversacion { Paso = Paso.EsperandoCedula, ServicioId = servicio });
                            await bot.SendMessage(chat, "Escribe tu cédula para verificar tu correo y continuar con el servicio elegido.",
                                replyMarkup: CrearBotonCancelar(), cancellationToken: ct);
                        }
                        else await MostrarVehiculosSolicitud(bot, chat, servicio, ct);
                        break;
                    case "placa":
                        if (datos.Length != 4) return;
                        ConvertirServicioYPlaca(chat, int.Parse(datos[2], CultureInfo.InvariantCulture), datos[3]);
                        await bot.SendMessage(chat, "Escribe el horario preferido como dd/MM/yyyy HH:mm (hora de Colombia). El servicio debe terminar antes o a las 18:00 y comenzar desde las 06:00.",
                            replyMarkup: BotonesSolicitud(int.Parse(datos[2], CultureInfo.InvariantCulture)), cancellationToken: ct);
                        break;
                    case "enviar":
                        var pendiente = BuscarConversacion(chat);
                        if (pendiente?.Paso != Paso.RevisandoSolicitud || pendiente.SolicitudId != datos[2])
                            throw new InvalidOperationException("El resumen ya no está vigente. Abre una solicitud nueva.");
                        new SolicitudAgendaService().Solicitar(chat, pendiente.SolicitudId, pendiente.Placa, pendiente.ServicioId, pendiente.Fecha);
                        EliminarConversacion(chat);
                        await bot.SendMessage(chat, $"Recibimos tu solicitud para {pendiente.Fecha:dd/MM/yyyy HH:mm}. Te avisaremos cuando el taller confirme.",
                            replyMarkup: CrearMenu(), cancellationToken: ct);
                        break;
                    case "aceptar":
                    case "rechazar":
                        if (datos.Length != 4) return;
                        bool acepta = datos[1] == "aceptar";
                        new SolicitudAgendaService().Responder(chat, datos[2], int.Parse(datos[3], CultureInfo.InvariantCulture), acepta);
                        await bot.SendMessage(chat, acepta ? "Tu cita quedó reservada. Consulta el horario en Mis citas." :
                            "Rechazaste la propuesta. El taller puede ofrecer otro horario.", replyMarkup: CrearMenu(), cancellationToken: ct);
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
            { await bot.SendMessage(chat, ex.Message, replyMarkup: CrearBotonVolverMenu(), cancellationToken: ct); }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Error de solicitud de agenda: " + ex.GetType().Name);
                await bot.SendMessage(chat, "No se pudo completar la operación. Consulta Mis citas antes de reintentar.",
                    replyMarkup: CrearBotonVolverMenu(), cancellationToken: ct);
            }
        }

        private void ConvertirServicioYPlaca(long chat, int servicio, string placa)
        {
            if (!vinculacion.ConsultarVehiculosVinculados(chat).Any(v => v.Placa == placa))
                throw new InvalidOperationException("Elige uno de tus vehículos vinculados.");
            GuardarConversacion(chat, new PasoConversacion { Paso = Paso.EsperandoHorario, ServicioId = servicio, Placa = placa });
        }

        private async Task MostrarVehiculosSolicitud(ITelegramBotClient bot, long chat, int servicio, CancellationToken ct)
        {
            if (!CatalogoSolicitud().Any(s => s.ArticuloId == servicio))
            {
                await bot.SendMessage(chat, "El servicio ya no está disponible.", replyMarkup: CrearBotonVolverMenu(), cancellationToken: ct);
                return;
            }
            var filas = vinculacion.ConsultarVehiculosVinculados(chat).Select(v => new[]
            {
                InlineKeyboardButton.WithCallbackData(v.Placa, $"sa:placa:{servicio}:{v.Placa}")
            }).ToList();
            string mensaje = filas.Count == 0 ? "Necesitas un vehículo registrado a tu nombre. Contacta al taller para registrarlo." :
                "Selecciona el vehículo para la solicitud.";
            filas.Add(new[] { BotonVolverMenu() });
            await bot.SendMessage(chat, mensaje, replyMarkup: new InlineKeyboardMarkup(filas), cancellationToken: ct);
        }

        private async Task PrepararHorario(ITelegramBotClient bot, long chat, string texto, PasoConversacion estado, CancellationToken ct)
        {
            try
            {
                if (!DateTime.TryParseExact(texto.Trim(), "dd'/'MM'/'yyyy HH':'mm", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime fecha))
                    throw new ArgumentException("Escribe la fecha y hora como dd/MM/yyyy HH:mm.");
                var servicio = CatalogoSolicitud().FirstOrDefault(s => s.ArticuloId == estado.ServicioId);
                if (servicio == null) throw new ArgumentException("El servicio ya no está disponible.");
                SolicitudAgendaService.ValidarHora(fecha, servicio.Duracion);
                estado.Fecha = fecha;
                estado.SolicitudId = Guid.NewGuid().ToString("N");
                estado.Paso = Paso.RevisandoSolicitud;
                await bot.SendMessage(chat, $"{servicio.Nombre} ({servicio.Duracion} min) · {estado.Placa} · {fecha:dd/MM/yyyy HH:mm} (Colombia). El horario queda por confirmar.",
                    replyMarkup: BotonesSolicitud(estado.ServicioId, estado.SolicitudId), cancellationToken: ct);
            }
            catch (ArgumentException ex)
            { await bot.SendMessage(chat, ex.Message, replyMarkup: BotonesSolicitud(estado.ServicioId), cancellationToken: ct); }
        }

        private static InlineKeyboardMarkup BotonesSolicitud(int servicio, string id = null)
        {
            var filas = new List<InlineKeyboardButton[]>();
            if (id != null) filas.Add(new[] { InlineKeyboardButton.WithCallbackData("Enviar solicitud", "sa:enviar:" + id) });
            filas.Add(new[] { InlineKeyboardButton.WithCallbackData("Volver", "sa:servicio:" + servicio),
                InlineKeyboardButton.WithCallbackData("Cancelar", "menu_principal") });
            return new InlineKeyboardMarkup(filas);
        }

        private static async Task MostrarSolicitudes(ITelegramBotClient bot, long chat, CancellationToken ct)
        {
            foreach (var s in new SolicitudAgendaService().ConsultarCliente(chat))
            {
                string titulo = s.Estado == "RECIBIDA" || s.Estado == "PROPUESTA" ? "Por confirmar" : "Solicitud";
                await bot.SendMessage(chat, $"{titulo} · {TextoSolicitud(s)}", replyMarkup: BotonesPropuesta(s), cancellationToken: ct);
            }
        }

        private static string TextoSolicitud(SolicitudAgenda s)
        {
            DateTime fecha = s.Alternativa ?? s.Fecha;
            string estado = s.Estado == "PROPUESTA" ? "Horario alternativo sujeto a disponibilidad hasta que lo aceptes." :
                s.Estado == "CONFIRMADA" ? "Cita confirmada." : s.Estado == "CERRADA" ? "El taller cerró la solicitud." : s.Estado;
            return $"{fecha:dd/MM/yyyy HH:mm} (Colombia) · {s.Placa} · {s.Servicio} · {estado}";
        }

        private static InlineKeyboardMarkup BotonesPropuesta(SolicitudAgenda s) => s.Estado == "PROPUESTA"
            ? new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("Aceptar", $"sa:aceptar:{s.Id}:{s.Version}"),
                    InlineKeyboardButton.WithCallbackData("Rechazar", $"sa:rechazar:{s.Id}:{s.Version}") },
                new[] { BotonVolverMenu() }
            }) : CrearBotonVolverMenu();

        private async Task EnviarAvisosAgenda(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    var servicio = new SolicitudAgendaService();
                    foreach (var s in servicio.ConsultarAvisos())
                    {
                        bool enviado = false;
                        if (s.Chat.HasValue)
                        {
                            try
                            {
                                await cliente.SendMessage(s.Chat.Value, TextoSolicitud(s), replyMarkup: BotonesPropuesta(s), cancellationToken: ct);
                                enviado = true;
                            }
                            catch (Exception) when (!ct.IsCancellationRequested) { }
                        }
                        servicio.RegistrarAviso(s, enviado);
                    }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { return; }
                catch (Exception ex) { Console.Error.WriteLine("Avisos de agenda: " + ex.GetType().Name); }
                try { await Task.Delay(TimeSpan.FromSeconds(15), ct); }
                catch (OperationCanceledException) { return; }
            }
        }

        private async Task GestionarDesvinculacion(ITelegramBotClient bot, long chatId, string codigo, CancellationToken cancellationToken)
        {
            try
            {
                if (codigo == null)
                {
                    CancelarVinculacion(chatId);
                    Cliente clienteVinculado = vinculacion.BuscarClienteVinculado(chatId);
                    if (clienteVinculado == null)
                    {
                        await bot.SendMessage(chatId, "Este chat no tiene una cuenta vinculada.",
                            replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
                        return;
                    }
                    var confirmacion = new ConfirmacionDesvinculacion
                    {
                        Cedula = clienteVinculado.Cedula, Codigo = Guid.NewGuid().ToString("N"), Vence = DateTime.UtcNow.AddMinutes(5)
                    };
                    lock (candadoConversaciones) desvinculaciones[chatId] = confirmacion;
                    var botones = new InlineKeyboardMarkup(new[]
                    {
                        new[] { InlineKeyboardButton.WithCallbackData("Confirmar desvinculación", PrefijoConfirmarDesvinculacion + confirmacion.Codigo) },
                        new[] { InlineKeyboardButton.WithCallbackData("Cancelar", "menu_principal") }
                    });
                    await bot.SendMessage(chatId, "¿Desvincular esta cuenta del chat? Para volver a consultar tendrás que verificar tu correo.",
                        replyMarkup: botones, cancellationToken: cancellationToken);
                    return;
                }

                ConfirmacionDesvinculacion pendiente;
                lock (candadoConversaciones)
                {
                    if (!desvinculaciones.TryGetValue(chatId, out pendiente) ||
                        !string.Equals(pendiente.Codigo, codigo, StringComparison.Ordinal))
                        pendiente = null;
                    else
                        desvinculaciones.Remove(chatId);
                }

                string respuesta = pendiente != null && pendiente.Vence > DateTime.UtcNow &&
                    vinculacion.DesvincularCuenta(chatId, pendiente.Cedula)
                    ? "Cuenta desvinculada. Para consultar otros datos, escribe /vincular y verifica el correo de la cuenta correspondiente."
                    : "La confirmación venció o el vínculo cambió. Si quieres desvincular la cuenta actual, vuelve a elegir la opción.";
                await bot.SendMessage(chatId, respuesta, replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("No se pudo desvincular el chat: " + ex);
                await bot.SendMessage(chatId, "No pude desvincular la cuenta. Inténtalo más tarde.",
                    replyMarkup: CrearMenu(), cancellationToken: cancellationToken);
            }
        }

        private static bool EsChatPrivado(Message mensaje)
        {
            return mensaje.Chat.Type == ChatType.Private;
        }

        private void GuardarConversacion(long chatId, PasoConversacion paso)
        {
            lock (candadoConversaciones)
            {
                Conversacion anterior = conversaciones.Find(c => c.ChatId == chatId);
                if (anterior != null) conversaciones.Remove(anterior);
                conversaciones.Add(new Conversacion { ChatId = chatId, Paso = paso });
            }
        }

        private PasoConversacion BuscarConversacion(long chatId)
        {
            lock (candadoConversaciones)
            {
                Conversacion conversacion = conversaciones.Find(c => c.ChatId == chatId);
                return conversacion == null ? null : conversacion.Paso;
            }
        }

        private void ActualizarPaso(long chatId, Paso nuevoPaso)
        {
            lock (candadoConversaciones)
            {
                Conversacion conversacion = conversaciones.Find(c => c.ChatId == chatId);
                if (conversacion != null) conversacion.Paso.Paso = nuevoPaso;
            }
        }

        private void EliminarConversacion(long chatId)
        {
            lock (candadoConversaciones)
            {
                Conversacion conversacion = conversaciones.Find(c => c.ChatId == chatId);
                if (conversacion != null) conversaciones.Remove(conversacion);
            }
        }

        private static Task PedirChatPrivado(ITelegramBotClient bot, long chatId, CancellationToken cancellationToken)
        {
            return bot.SendMessage(chatId,
                "Abre un chat privado con GOT-AUTO y escribe /menu para consultar tus datos o agendar.",
                cancellationToken: cancellationToken);
        }

        private static InlineKeyboardMarkup CrearMenu()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("🧰 Servicios", "servicios") },
                new[] { InlineKeyboardButton.WithCallbackData(
                    SolicitudAgendaService.Habilitado ? "📅 Solicitar cita" : "📅 Agendar cita", "agendar") },
                new[] { InlineKeyboardButton.WithCallbackData("📅 Mis citas", "citas") },
                new[] { InlineKeyboardButton.WithCallbackData("🚗 Mis vehículos", "vehiculos") },
                new[] { InlineKeyboardButton.WithCallbackData("🔧 Mis mantenimientos", "mantenimientos") },
                new[] { InlineKeyboardButton.WithCallbackData("Desvincular mi cuenta", "desvincular") }
            });
        }

        private static InlineKeyboardMarkup CrearBotonCancelar()
        {
            return new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("❌ Cancelar vinculación", "cancelar_vinculacion") }
            });
        }

        private bool CancelarVinculacion(long chatId)
        {
            bool citaCancelada = agendamiento.Cancelar(chatId) || BuscarConversacion(chatId)?.ServicioId > 0;
            vinculacion.CancelarSolicitud(chatId);
            lock (candadoConversaciones) desvinculaciones.Remove(chatId);
            EliminarConversacion(chatId);
            return citaCancelada;
        }

        private static InlineKeyboardButton BotonVolverMenu() =>
            InlineKeyboardButton.WithCallbackData("← Volver al menú", "menu_principal");

        private static InlineKeyboardMarkup CrearBotonVolverMenu() => new InlineKeyboardMarkup(BotonVolverMenu());

        private static List<string> ConsultarServicios()
        {
            var lineas = new List<string> { "Servicios disponibles:" };
            try
            {
                var articulos = new ArticuloService(new ArticuloRepository(), new ProveedorRepository())
                    .ConsultarCatalogoPublico().OrderBy(servicio => servicio.Nombre).ToList();
                if (articulos.Count == 0) lineas.Add("Por ahora no hay servicios registrados.");
                else lineas.AddRange(articulos.Select(servicio =>
                    "• " + servicio.Nombre + " — " + servicio.PrecioVenta.ToString("C") +
                    (servicio.Duracion > 0 ? " · " + servicio.Duracion + " min" : string.Empty)));
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("No se pudieron consultar servicios desde Telegram: " + ex);
                lineas.Add("No pude consultar los servicios en este momento. Inténtalo más tarde.");
            }
            return lineas;
        }

        private static Task ProcesarErrorAsync(ITelegramBotClient bot, Exception exception,
            HandleErrorSource origen, CancellationToken cancellationToken)
        {
            Console.Error.WriteLine("Error de Telegram (" + origen + "): " + exception);
            return Task.CompletedTask;
        }

        private sealed class ConfirmacionDesvinculacion
        {
            public string Cedula { get; set; }
            public string Codigo { get; set; }
            public DateTime Vence { get; set; }
        }

        private enum Paso { EsperandoCedula, EsperandoCodigo, EsperandoHorario, RevisandoSolicitud }
        private enum AccionConsulta { Citas, Vehiculos, HistorialCitas, Mantenimientos, Agendar }

        private sealed class PasoConversacion
        {
            public Paso Paso { get; set; }
            public AccionConsulta? Accion { get; set; }
            public int ServicioId { get; set; }
            public string Placa { get; set; }
            public string SolicitudId { get; set; }
            public DateTime Fecha { get; set; }
        }

        private sealed class Conversacion
        {
            public long ChatId { get; set; }
            public PasoConversacion Paso { get; set; }
        }
    }
}
