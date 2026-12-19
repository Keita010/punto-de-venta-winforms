using System;
using System.Data;
using System.Globalization;
using PuntoDeVenta.Database;

namespace PuntoDeVenta.Data
{
    public sealed class Cliente : PersonaBase
    {
        public override int Codigo { get; set; }
        public override string Rfc { get; set; } = string.Empty;
        public override string Nombre { get; set; } = string.Empty;
        public override string Direccion { get; set; } = string.Empty;
        public override string Telefono { get; set; } = string.Empty;
        public override string Email { get; set; } = string.Empty;

        public override bool Guardar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO clientes (codigo, rfc, nombre, direccion, telefono, email)
                VALUES (@codigo, @rfc, @nombre, @direccion, @telefono, @email)
                """;
            AddParameters(command);
            return command.ExecuteNonQuery() > 0;
        }

        public override bool Eliminar(int codigo)
        {
            using var connection = DatabaseConnection.Open();
            using var pendingDebt = connection.CreateCommand();
            pendingDebt.CommandText =
                "SELECT COUNT(*) FROM deudores WHERE codcliente = @codigo AND deuda > 0";
            pendingDebt.Parameters.AddWithValue("@codigo", codigo);
            if (Convert.ToInt32(pendingDebt.ExecuteScalar(), CultureInfo.InvariantCulture) > 0)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar un cliente con saldo pendiente.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM clientes WHERE codigo = @codigo";
            command.Parameters.AddWithValue("@codigo", codigo);
            return command.ExecuteNonQuery() > 0;
        }

        public override bool Modificar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE clientes
                SET rfc = @rfc, nombre = @nombre, direccion = @direccion,
                    telefono = @telefono, email = @email
                WHERE codigo = @codigo
                """;
            AddParameters(command);
            return command.ExecuteNonQuery() > 0;
        }

        public override DataTable Reporte()
        {
            return Query(
                "SELECT codigo, rfc, nombre, direccion, telefono, email " +
                "FROM clientes ORDER BY codigo");
        }

        public override DataTable Consulta(int codigo)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT codigo, rfc, nombre, direccion, telefono, email
                FROM clientes
                WHERE codigo = @codigo
                """;
            command.Parameters.AddWithValue("@codigo", codigo);
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        private void AddParameters(MySqlConnector.MySqlCommand command)
        {
            command.Parameters.AddWithValue("@codigo", Codigo);
            command.Parameters.AddWithValue("@rfc", Rfc);
            command.Parameters.AddWithValue("@nombre", Nombre);
            command.Parameters.AddWithValue("@direccion", Direccion);
            command.Parameters.AddWithValue("@telefono", Telefono);
            command.Parameters.AddWithValue("@email", Email);
        }

        private static DataTable Query(string sql)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }
    }
}
