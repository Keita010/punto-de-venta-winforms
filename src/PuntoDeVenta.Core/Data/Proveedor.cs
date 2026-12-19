using System.Data;
using MySqlConnector;
using PuntoDeVenta.Database;

namespace PuntoDeVenta.Data
{
    public sealed class Proveedor : PersonaBase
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
                INSERT INTO proveedores (codigo, rfc, nombre, direccion, telefono, email)
                VALUES (@codigo, @rfc, @nombre, @direccion, @telefono, @email)
                """;
            AddParameters(command);
            return command.ExecuteNonQuery() > 0;
        }

        public override bool Eliminar(int codigo)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM proveedores WHERE codigo = @codigo";
            command.Parameters.AddWithValue("@codigo", codigo);
            return command.ExecuteNonQuery() > 0;
        }

        public override bool Modificar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE proveedores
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
                "FROM proveedores ORDER BY codigo");
        }

        public override DataTable Consulta(int codigo)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT codigo, rfc, nombre, direccion, telefono, email
                FROM proveedores
                WHERE codigo = @codigo
                """;
            command.Parameters.AddWithValue("@codigo", codigo);
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        private void AddParameters(MySqlCommand command)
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
