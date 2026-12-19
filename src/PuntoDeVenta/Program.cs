using System;
using System.Threading;
using System.Windows.Forms;
using MySqlConnector;
using PuntoDeVenta.Forms;

namespace PuntoDeVenta
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            Application.Run(new LoginForm());
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            string message = e.Exception is MySqlException
                ? "No se pudo conectar con la base de datos. " +
                  "Revisa las variables POS_DB_* y que MySQL esté disponible."
                : "Ocurrió un error inesperado: " + e.Exception.Message;
            MessageBox.Show(message, "Punto de Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
