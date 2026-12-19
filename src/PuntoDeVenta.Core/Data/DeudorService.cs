using System;

namespace PuntoDeVenta.Data
{
    public static class DeudorService
    {
        public static void RegistrarCargo(int codigoCliente, decimal cantidad)
        {
            if (codigoCliente <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(codigoCliente));
            }
            if (cantidad <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad));
            }

            using var connection = Database.DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO deudores (codcliente, deuda)
                VALUES (@codigo, @cantidad)
                ON DUPLICATE KEY UPDATE deuda = deuda + @cantidad
                """;
            command.Parameters.AddWithValue("@codigo", codigoCliente);
            command.Parameters.AddWithValue("@cantidad", cantidad);
            command.ExecuteNonQuery();
        }
    }
}
