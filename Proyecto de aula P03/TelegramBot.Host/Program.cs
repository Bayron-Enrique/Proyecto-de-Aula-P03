using System;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using TelegramBot;

namespace TelegramBot.Host
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] argumentos)
        {
            if (argumentos.Length == 1 && argumentos[0] == "--simular-cita")
            {
                SimuladorAgendamiento.EjecutarAsync().GetAwaiter().GetResult();
                return;
            }

            // Muestra en la consola los errores técnicos que LOGICA registra con Trace.
            Trace.Listeners.Add(new TextWriterTraceListener(Console.Error));
            Trace.AutoFlush = true;

            bool usarVentana = argumentos.Length == 1 && argumentos[0] == "--ventana-token";
            string token = usarVentana
                ? LeerTokenEnVentana()
                : Environment.GetEnvironmentVariable("TALLER_TELEGRAM_BOT_TOKEN");
            if (string.IsNullOrWhiteSpace(token) && !usarVentana)
            {
                if (Console.IsInputRedirected)
                {
                    Console.Error.WriteLine("Configura la variable de entorno TALLER_TELEGRAM_BOT_TOKEN con el token del bot.");
                    return;
                }

                token = LeerToken();
            }
            if (string.IsNullOrWhiteSpace(token)) return;

            using (var cancellation = new CancellationTokenSource())
            {
                Console.CancelKeyPress += (sender, args) =>
                {
                    args.Cancel = true;
                    cancellation.Cancel();
                };

                try
                {
                    var bot = new BotTelegram(token);
                    bot.Iniciar(cancellation.Token);
                    Console.WriteLine("Bot GOT-AUTO iniciado. Déjalo abierto para mantenerlo activo.");
                    Console.WriteLine("Presiona Ctrl+C para detenerlo.");

                    while (!cancellation.IsCancellationRequested)
                        Thread.Sleep(500);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine("No se pudo iniciar el bot: " + ex.Message);
                    if (!Console.IsInputRedirected)
                    {
                        Console.WriteLine("Presiona una tecla para cerrar.");
                        Console.ReadKey(intercept: true);
                    }
                }
            }
        }

        private static string LeerTokenEnVentana()
        {
            Application.EnableVisualStyles();
            using (var ventana = new Form
            {
                Text = "GOT-AUTO | Token de Telegram",
                AutoScaleMode = AutoScaleMode.Font,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                ClientSize = new Size(440, 125),
                MaximizeBox = false,
                MinimizeBox = false,
                TopMost = true
            })
            {
                var etiqueta = new Label
                {
                    Text = "Token nuevo de BotFather",
                    AutoSize = true,
                    Location = new Point(16, 16),
                    TabIndex = 0
                };
                var campo = new TextBox
                {
                    UseSystemPasswordChar = true,
                    ShortcutsEnabled = true,
                    Location = new Point(16, 40),
                    Width = 408,
                    TabIndex = 1
                };
                var iniciar = new Button
                {
                    Text = "Iniciar bot",
                    Enabled = false,
                    DialogResult = DialogResult.OK,
                    Location = new Point(236, 80),
                    Size = new Size(90, 28),
                    TabIndex = 2
                };
                var cancelar = new Button
                {
                    Text = "Cancelar",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(334, 80),
                    Size = new Size(90, 28),
                    TabIndex = 3
                };

                campo.TextChanged += (sender, args) => iniciar.Enabled = !string.IsNullOrWhiteSpace(campo.Text);
                ventana.Controls.AddRange(new Control[] { etiqueta, campo, iniciar, cancelar });
                ventana.AcceptButton = iniciar;
                ventana.CancelButton = cancelar;
                ventana.ActiveControl = campo;
                return ventana.ShowDialog() == DialogResult.OK ? campo.Text.Trim() : null;
            }
        }

        private static string LeerToken()
        {
            Console.WriteLine("Pega el token de BotFather y presiona Enter. La entrada está oculta.");
            Console.WriteLine("Presiona Esc o Enter sin escribir para salir.");
            var token = new StringBuilder();
            while (true)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(intercept: true);
                switch (tecla.Key)
                {
                    case ConsoleKey.Enter:
                        return token.ToString().Trim();
                    case ConsoleKey.Escape:
                        return null;
                    case ConsoleKey.Backspace:
                        if (token.Length > 0) token.Length--;
                        break;
                    default:
                        if (!char.IsControl(tecla.KeyChar)) token.Append(tecla.KeyChar);
                        break;
                }
            }
        }
    }
}
