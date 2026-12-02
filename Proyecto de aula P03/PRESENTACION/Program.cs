using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRESENTACION
{
    internal static class Program
    {
        private static Process procesoTelegram;

        // <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IniciarTelegram();
            Application.ApplicationExit += DetenerTelegram;

            Application.Run(new FrmLogin());
        }

        private static void IniciarTelegram()
        {
            // Evita iniciar dos procesos de polling si el bot ya está abierto.
            Process[] procesosActivos = Process.GetProcessesByName("TelegramBot.Host");
            if (procesosActivos.Length > 0)
            {
                foreach (Process proceso in procesosActivos)
                    proceso.Dispose();
                return;
            }

            string carpetaBot = Path.Combine(Application.StartupPath, "TelegramBotHost");
            string ejecutableBot = Path.Combine(carpetaBot, "TelegramBot.Host.exe");

            if (!File.Exists(ejecutableBot))
            {
                MessageBox.Show(
                    "No se encontró TelegramBot.Host.exe. Compila nuevamente la solución para copiar el bot junto a Presentación.",
                    "No se pudo iniciar Telegram",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                procesoTelegram = Process.Start(new ProcessStartInfo
                {
                    FileName = ejecutableBot,
                    WorkingDirectory = carpetaBot,
                    UseShellExecute = true,
                    CreateNoWindow = false
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir la consola del bot de Telegram. " + ex.Message,
                    "No se pudo iniciar Telegram",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static void DetenerTelegram(object sender, EventArgs e)
        {
            if (procesoTelegram == null)
                return;

            try
            {
                if (!procesoTelegram.HasExited)
                    procesoTelegram.Kill();
            }
            catch (InvalidOperationException)
            {
                // El proceso ya terminó.
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Windows ya no permite cerrar el proceso.
            }
            finally
            {
                procesoTelegram.Dispose();
                procesoTelegram = null;
            }
        }
    }
}
