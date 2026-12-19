using System;

namespace PuntoDeVenta.Security
{
    public static class AppSession
    {
        public static string UsuarioActual { get; private set; } = string.Empty;
        public static string RolActual { get; private set; } = string.Empty;

        public static bool EsAdministrador =>
            string.Equals(RolActual, "ADMINISTRADOR", StringComparison.OrdinalIgnoreCase);

        public static void Iniciar(string usuario, string rol)
        {
            UsuarioActual = usuario ?? string.Empty;
            RolActual = rol ?? string.Empty;
        }
    }
}
