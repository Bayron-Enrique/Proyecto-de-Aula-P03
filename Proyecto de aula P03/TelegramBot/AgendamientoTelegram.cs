using ENTIDADES;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace TelegramBot
{
    internal sealed class AgendamientoTelegram
    {
        internal delegate Agenda RegistrarCita(string cedula, string placa, int servicioId, DateTime fecha,
            DateTime ahora, out string mensaje, out bool puedeCambiarFecha);

        private const string Prefijo = "agenda:";
        private const string FormatoFecha = "dd/MM/yyyy HH:mm";
        private const int OpcionesPorPagina = 8;
        private static readonly TimeZoneInfo ZonaColombia = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");

        private readonly Func<long, Cliente> buscarCliente;
        private readonly Func<string, List<Vehiculo>> consultarVehiculos;
        private readonly Func<List<Servicio>> consultarServicios;
        private readonly RegistrarCita registrar;
        private readonly Dictionary<long, Reserva> reservas = new Dictionary<long, Reserva>();

        internal AgendamientoTelegram(Func<long, Cliente> buscarCliente, Func<string, List<Vehiculo>> consultarVehiculos,
            Func<List<Servicio>> consultarServicios, RegistrarCita registrar)
        {
            this.buscarCliente = buscarCliente;
            this.consultarVehiculos = consultarVehiculos;
            this.consultarServicios = consultarServicios;
            this.registrar = registrar;
        }

        internal static bool EsBotonDeAgenda(string dato)
        {
            return dato != null && dato.StartsWith(Prefijo, StringComparison.Ordinal);
        }

        internal bool Cancelar(long chatId)
        {
            lock (reservas) return reservas.Remove(chatId);
        }

        internal async Task Iniciar(ITelegramBotClient bot, long chatId, Cliente cliente, CancellationToken token)
        {
            Cancelar(chatId);
            List<Vehiculo> vehiculos = consultarVehiculos(cliente.Cedula);
            if (vehiculos.Count == 0)
            {
                await bot.SendMessage(chatId, "Necesitas un vehículo registrado a tu nombre para agendar una cita.",
                    cancellationToken: token);
                return;
            }

            List<Servicio> servicios = consultarServicios().Where(servicio => servicio.Duracion > 0)
                .OrderBy(servicio => servicio.Nombre).ToList();
            if (servicios.Count == 0)
            {
                await bot.SendMessage(chatId, "Por ahora no hay servicios disponibles para agendar.", cancellationToken: token);
                return;
            }

            var reserva = new Reserva(cliente.Cedula, vehiculos, servicios);
            lock (reservas) reservas[chatId] = reserva;
            await bot.SendMessage(chatId, "Elige el vehículo para tu cita.",
                replyMarkup: CrearOpciones(reserva, 0), cancellationToken: token);
        }

        internal async Task<bool> ProcesarTexto(ITelegramBotClient bot, long chatId, string texto, CancellationToken token)
        {
            string mensaje;
            InlineKeyboardMarkup teclado = null;
            lock (reservas)
            {
                if (!reservas.TryGetValue(chatId, out Reserva reserva)) return false;

                if (reserva.Paso != Paso.Fecha)
                {
                    mensaje = "Usa los botones de la cita o escribe /cancelar.";
                }
                else
                {
                    DateTime ahora = HoraColombia();
                    if (!DateTime.TryParseExact(texto.Trim(), FormatoFecha, CultureInfo.InvariantCulture,
                            DateTimeStyles.None, out DateTime fecha) || fecha <= ahora || fecha > ahora.AddYears(5))
                    {
                        mensaje = SolicitarFecha(ahora);
                        teclado = CrearCancelar(reserva);
                    }
                    else
                    {
                        reserva.Fecha = fecha;
                        reserva.Avanzar(Paso.Confirmacion);
                        mensaje = "Revisa tu cita antes de confirmar.\n" + Resumen(reserva);
                        teclado = new InlineKeyboardMarkup(new[]
                        {
                            new[] { Boton(reserva, "Confirmar cita", "confirmar") },
                            new[] { Boton(reserva, "Cambiar fecha", "fecha"), Boton(reserva, "Cancelar", "cancelar") }
                        });
                    }
                }
            }

            await bot.SendMessage(chatId, mensaje, replyMarkup: teclado, cancellationToken: token);
            return true;
        }

        internal async Task ProcesarBoton(ITelegramBotClient bot, long chatId, string dato, CancellationToken token)
        {
            string[] partes = dato.Split(':');
            string mensaje = "Ese botón ya no está activo. Usa los botones del paso actual o abre /menu.";
            InlineKeyboardMarkup teclado = null;
            Reserva porConfirmar = null;

            lock (reservas)
            {
                if (partes.Length == 4 && reservas.TryGetValue(chatId, out Reserva reserva) && partes[1] == reserva.Id)
                {
                    string accion = partes[2];
                    bool esNumero = int.TryParse(partes[3], NumberStyles.None, CultureInfo.InvariantCulture, out int indice);
                    switch (accion)
                    {
                        case "cancelar":
                            reservas.Remove(chatId);
                            mensaje = "Agendamiento cancelado. Escribe /menu para volver.";
                            break;
                        case "pagina" when esNumero && EsSeleccion(reserva.Paso) &&
                            indice < CantidadOpciones(reserva):
                            mensaje = reserva.Paso == Paso.Vehiculo ? "Elige el vehículo para tu cita." : "Elige el servicio para tu cita.";
                            teclado = CrearOpciones(reserva, indice);
                            break;
                        case "vehiculo" when reserva.Paso == Paso.Vehiculo && esNumero && indice < reserva.Vehiculos.Count:
                            reserva.Vehiculo = reserva.Vehiculos[indice];
                            reserva.Avanzar(Paso.Servicio);
                            mensaje = "Elige el servicio para tu cita.";
                            teclado = CrearOpciones(reserva, 0);
                            break;
                        case "servicio" when reserva.Paso == Paso.Servicio && esNumero && indice < reserva.Servicios.Count:
                            reserva.Servicio = reserva.Servicios[indice];
                            goto case "fecha";
                        case "fecha":
                            if (reserva.Servicio == null) break;
                            reserva.Avanzar(Paso.Fecha);
                            mensaje = SolicitarFecha(HoraColombia());
                            teclado = CrearCancelar(reserva);
                            break;
                        case "confirmar" when reserva.Paso == Paso.Confirmacion:
                            // Consumir la confirmación antes de guardar evita duplicados si vuelven a pulsar el botón.
                            reservas.Remove(chatId);
                            porConfirmar = reserva;
                            break;
                    }
                }
            }

            if (porConfirmar != null)
            {
                try
                {
                    Cliente cliente = buscarCliente(chatId);
                    if (cliente == null || cliente.Cedula != porConfirmar.Cedula)
                    {
                        mensaje = "Tu cuenta vinculada cambió. Abre /menu para iniciar otra cita.";
                    }
                    else
                    {
                        Agenda cita = registrar(cliente.Cedula, porConfirmar.Vehiculo.Placa, porConfirmar.Servicio.ArticuloId,
                            porConfirmar.Fecha, HoraColombia(), out string motivo, out bool puedeCambiarFecha);
                        if (cita != null)
                        {
                            mensaje = "Cita #" + cita.AgendaID + " registrada como pendiente.\n" +
                                Resumen(porConfirmar) + "\nPuedes verla en Mis citas desde /menu.";
                        }
                        else if (puedeCambiarFecha)
                        {
                            lock (reservas)
                            {
                                if (!reservas.ContainsKey(chatId))
                                {
                                    // Un intento nuevo usa botones distintos a los de la cita rechazada.
                                    porConfirmar.Avanzar(Paso.Fecha);
                                    reservas.Add(chatId, porConfirmar);
                                    teclado = CrearCancelar(porConfirmar);
                                }
                            }
                            mensaje = motivo + (teclado == null ? "" : " Prueba otra fecha u hora, o escribe /cancelar.");
                        }
                        else
                        {
                            mensaje = motivo + " Abre /menu para iniciar otra cita.";
                        }
                    }
                }
                catch (Exception error)
                {
                    Console.Error.WriteLine("Error al guardar una cita de Telegram: " + error);
                    mensaje = "No pude confirmar el registro. Revisa Mis citas en /menu antes de volver a intentarlo.";
                }
            }

            await bot.SendMessage(chatId, mensaje, replyMarkup: teclado, cancellationToken: token);
        }

        private static DateTime HoraColombia()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ZonaColombia);
        }

        private static string SolicitarFecha(DateTime ahora)
        {
            return "Escribe una fecha y hora futura (hora Colombia), con el formato DD/MM/AAAA HH:mm. Ejemplo: " +
                ahora.Date.AddDays(1).AddHours(10).ToString(FormatoFecha, CultureInfo.InvariantCulture) + ".";
        }

        private static string Resumen(Reserva reserva)
        {
            return "Vehículo: " + reserva.Vehiculo.Placa + "\nServicio: " + reserva.Servicio.Nombre +
                "\nFecha: " + reserva.Fecha.ToString(FormatoFecha, CultureInfo.InvariantCulture) + " (hora Colombia)";
        }

        private static bool EsSeleccion(Paso paso)
        {
            return paso == Paso.Vehiculo || paso == Paso.Servicio;
        }

        private static int CantidadOpciones(Reserva reserva)
        {
            return reserva.Paso == Paso.Vehiculo ? reserva.Vehiculos.Count : reserva.Servicios.Count;
        }

        private static InlineKeyboardMarkup CrearOpciones(Reserva reserva, int inicio)
        {
            var filas = new List<InlineKeyboardButton[]>();
            int total = CantidadOpciones(reserva);
            for (int indice = inicio; indice < Math.Min(inicio + OpcionesPorPagina, total); indice++)
            {
                if (reserva.Paso == Paso.Vehiculo)
                {
                    Vehiculo vehiculo = reserva.Vehiculos[indice];
                    filas.Add(new[] { Boton(reserva, vehiculo.Placa + " · " + vehiculo.Marca, "vehiculo", indice) });
                }
                else
                {
                    Servicio servicio = reserva.Servicios[indice];
                    filas.Add(new[] { Boton(reserva, servicio.Nombre + " · " + servicio.Duracion + " min", "servicio", indice) });
                }
            }
            var navegacion = new List<InlineKeyboardButton>();
            if (inicio > 0) navegacion.Add(Boton(reserva, "Anterior", "pagina", Math.Max(0, inicio - OpcionesPorPagina)));
            if (inicio + OpcionesPorPagina < total) navegacion.Add(Boton(reserva, "Más opciones", "pagina", inicio + OpcionesPorPagina));
            if (navegacion.Count > 0) filas.Add(navegacion.ToArray());
            filas.Add(new[] { Boton(reserva, "Cancelar", "cancelar") });
            return new InlineKeyboardMarkup(filas);
        }

        private static InlineKeyboardMarkup CrearCancelar(Reserva reserva)
        {
            return new InlineKeyboardMarkup(Boton(reserva, "Cancelar", "cancelar"));
        }

        private static InlineKeyboardButton Boton(Reserva reserva, string texto, string accion, int indice = 0)
        {
            return InlineKeyboardButton.WithCallbackData(texto, Prefijo + reserva.Id + ":" + accion + ":" +
                indice.ToString(CultureInfo.InvariantCulture));
        }

        private enum Paso { Vehiculo, Servicio, Fecha, Confirmacion }

        private sealed class Reserva
        {
            internal Reserva(string cedula, List<Vehiculo> vehiculos, List<Servicio> servicios)
            {
                Cedula = cedula;
                Vehiculos = vehiculos;
                Servicios = servicios;
            }

            internal string Id { get; private set; } = Guid.NewGuid().ToString("N");
            internal string Cedula { get; }
            internal List<Vehiculo> Vehiculos { get; }
            internal List<Servicio> Servicios { get; }
            internal Paso Paso { get; private set; }
            internal Vehiculo Vehiculo { get; set; }
            internal Servicio Servicio { get; set; }
            internal DateTime Fecha { get; set; }

            internal void Avanzar(Paso siguiente)
            {
                Paso = siguiente;
                Id = Guid.NewGuid().ToString("N");
            }
        }
    }
}
