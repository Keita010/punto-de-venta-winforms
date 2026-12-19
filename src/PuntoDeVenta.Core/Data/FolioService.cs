using System;
using System.Globalization;
using PuntoDeVenta.Database;

namespace PuntoDeVenta.Data
{
    public static class FolioService
    {
        public static int Siguiente(string tabla)
        {
            string sql = tabla switch
            {
                "articulos" =>
                    "SELECT COALESCE(MAX(CAST(codigo AS UNSIGNED)), 0) + 1 FROM articulos",
                "clientes" => "SELECT COALESCE(MAX(codigo), 0) + 1 FROM clientes",
                "proveedores" => "SELECT COALESCE(MAX(codigo), 0) + 1 FROM proveedores",
                _ => throw new ArgumentException(
                    "Tabla no permitida para calcular el folio.", nameof(tabla))
            };

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            object result = command.ExecuteScalar();
            if (result == null || result == DBNull.Value)
            {
                return 1;
            }
            return Convert.ToInt32(result, CultureInfo.InvariantCulture);
        }
    }
}
