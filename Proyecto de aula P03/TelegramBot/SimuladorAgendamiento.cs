using ENTIDADES;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;

namespace TelegramBot
{
    public static class SimuladorAgendamiento
    {
        public static async Task EjecutarAsync()
        {
            const long chatId = 1;
            const string tokenFicticio = "123456789:AA_prueba_local_sin_conexion_123456789";
            var cliente = new Cliente { Cedula = "demo" };
            var vehiculos = new List<Vehiculo>
            {
                new Vehiculo { Placa = "DEM123", Marca = "Toyota", Cliente = cliente },
                new Vehiculo { Placa = "DEM45A", Marca = "Yamaha", Cliente = cliente }
            };
            var servicios = new List<Servicio>
            {
                new Servicio { ArticuloId = 1, Nombre = "Cambio de aceite", Duracion = 45 },
                new Servicio { ArticuloId = 2, Nombre = "Revisión de frenos", Duracion = 60 }
            };
            var citas = new List<Agenda>();
            var flujo = new AgendamientoTelegram(id => id == chatId ? cliente : null,
                cedula => vehiculos.Where(vehiculo => vehiculo.Cliente.Cedula == cedula).ToList(),
                () => servicios, RegistrarCita);

            using (var transporte = new TransporteConsola())
            using (var http = new HttpClient(transporte, disposeHandler: false))
            {
                var bot = new TelegramBotClient(tokenFicticio, http);
                Console.WriteLine("GOT-AUTO · Simulación local con datos de prueba.");
                Console.WriteLine("Escribe el número de una opción. Usa /menu para volver o /salir para cerrar.");
                MostrarMenu(transporte);

                while (true)
                {
                    Console.Write("> ");
                    string entrada = Console.ReadLine()?.Trim();
                    if (entrada == null || entrada.Equals("/salir", StringComparison.OrdinalIgnoreCase)) return;
                    if (entrada.Length == 0) continue;

                    if (entrada.Equals("/menu", StringComparison.OrdinalIgnoreCase))
                    {
                        flujo.Cancelar(chatId);
                        MostrarMenu(transporte);
                    }
                    else if (entrada.Equals("/cancelar", StringComparison.OrdinalIgnoreCase))
                    {
                        flujo.Cancelar(chatId);
                        Console.WriteLine("Agendamiento cancelado.");
                        MostrarMenu(transporte);
                    }
                    else if (int.TryParse(entrada, NumberStyles.None, CultureInfo.InvariantCulture, out int numero) &&
                        numero > 0 && numero <= transporte.Opciones.Count)
                    {
                        string accion = transporte.Opciones[numero - 1];
                        switch (accion)
                        {
                            case "agendar":
                                await flujo.Iniciar(bot, chatId, cliente, CancellationToken.None);
                                break;
                            case "citas":
                                Console.WriteLine(citas.Count == 0 ? "Aún no hay citas de prueba." : "Tus citas de prueba:");
                                foreach (Agenda cita in citas)
                                    Console.WriteLine($"#{cita.AgendaID} · {cita.Vehiculo.Placa} · {cita.ArticuloServicio.Nombre} · {cita.Fecha:dd/MM/yyyy HH:mm} · {cita.Estado}");
                                MostrarMenu(transporte);
                                break;
                            default:
                                await flujo.ProcesarBoton(bot, chatId, accion, CancellationToken.None);
                                break;
                        }
                    }
                    else if (!await flujo.ProcesarTexto(bot, chatId, entrada, CancellationToken.None))
                    {
                        Console.WriteLine("Elige el número de una opción o escribe /menu.");
                    }
                }
            }

            Agenda RegistrarCita(string cedula, string placa, int servicioId, DateTime fecha, DateTime ahora,
                out string mensaje, out bool puedeCambiarFecha)
            {
                if (fecha <= ahora)
                {
                    mensaje = "La fecha de la cita debe seguir siendo futura.";
                    puedeCambiarFecha = true;
                    return null;
                }

                Servicio servicio = servicios.Single(item => item.ArticuloId == servicioId);
                puedeCambiarFecha = citas.Any(cita => fecha < cita.Fecha.AddMinutes(((Servicio)cita.ArticuloServicio).Duracion) &&
                    cita.Fecha < fecha.AddMinutes(servicio.Duracion));
                mensaje = puedeCambiarFecha ? "Ese horario ya está ocupado en la simulación." : null;
                if (puedeCambiarFecha) return null;

                var agenda = new Agenda
                {
                    AgendaID = citas.Count + 1,
                    Fecha = fecha,
                    Estado = "PENDIENTE",
                    Vehiculo = vehiculos.Single(vehiculo => vehiculo.Placa == placa && vehiculo.Cliente.Cedula == cedula),
                    ArticuloServicio = servicio
                };
                citas.Add(agenda);
                return agenda;
            }
        }

        private static void MostrarMenu(TransporteConsola transporte)
        {
            Console.WriteLine("1. Agendar cita");
            Console.WriteLine("2. Mis citas");
            transporte.Opciones.Clear();
            transporte.Opciones.Add("agendar");
            transporte.Opciones.Add("citas");
        }

        private sealed class TransporteConsola : HttpMessageHandler
        {
            internal List<string> Opciones { get; } = new List<string>();

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                if (!request.RequestUri.AbsolutePath.EndsWith("/sendMessage", StringComparison.Ordinal))
                    throw new InvalidOperationException("Operación no disponible en la simulación.");

                using (JsonDocument respuesta = JsonDocument.Parse(await request.Content.ReadAsStringAsync()))
                {
                    JsonElement datos = respuesta.RootElement;
                    Console.WriteLine(datos.GetProperty("text").GetString());
                    Opciones.Clear();
                    if (datos.TryGetProperty("reply_markup", out JsonElement teclado))
                    {
                        foreach (JsonElement fila in teclado.GetProperty("inline_keyboard").EnumerateArray())
                        {
                            foreach (JsonElement boton in fila.EnumerateArray())
                            {
                                Opciones.Add(boton.GetProperty("callback_data").GetString());
                                Console.WriteLine($"{Opciones.Count}. {boton.GetProperty("text").GetString()}");
                            }
                        }
                    }
                }

                const string acuse = @"{""ok"":true,""result"":{""message_id"":1,""date"":1,""chat"":{""id"":1,""type"":""private""},""text"":""OK""}}";
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(acuse, Encoding.UTF8, "application/json")
                };
            }
        }
    }
}
