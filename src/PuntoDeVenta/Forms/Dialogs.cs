using System;
using System.Windows.Forms;
using MySqlConnector;

namespace PuntoDeVenta.Forms
{
    internal static class Dialogs
    {
        private const string Caption = "Punto de Venta";

        public static void Info(IWin32Window owner, string message)
        {
            MessageBox.Show(
                owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warn(IWin32Window owner, string message)
        {
            MessageBox.Show(
                owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(IWin32Window owner, string message)
        {
            MessageBox.Show(
                owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Error(IWin32Window owner, string context, Exception ex)
        {
            string message = ex is MySqlException
                ? "No se pudo completar la operación con la base de datos.\n\n" + ex.Message
                : context + "\n\n" + ex.Message;
            Error(owner, message);
        }
    }
}
