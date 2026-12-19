using System;
using System.Data;
using System.Globalization;
using PuntoDeVenta.Database;
using PuntoDeVenta.Security;

namespace PuntoDeVenta.Data
{
    public sealed class Usuario
    {
        public string Nombre { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;

        public bool Guardar()
        {
            if (string.IsNullOrWhiteSpace(Nombre)
                || string.IsNullOrWhiteSpace(Clave)
                || string.IsNullOrWhiteSpace(Rol))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText =
                "INSERT INTO usuarios (usuario, clave, rol) VALUES (@usuario, @clave, @rol)";
            command.Parameters.AddWithValue("@usuario", Nombre.Trim());
            command.Parameters.AddWithValue("@clave", PasswordHasher.Hash(Clave));
            command.Parameters.AddWithValue("@rol", Rol.Trim().ToUpperInvariant());
            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM usuarios WHERE usuario = @usuario";
            command.Parameters.AddWithValue("@usuario", nombre.Trim());
            return command.ExecuteNonQuery() > 0;
        }

        public bool Existe(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario";
            command.Parameters.AddWithValue("@usuario", nombre.Trim());
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
        }

        public int ContarAdministradores()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios WHERE rol = 'ADMINISTRADOR'";
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public DataTable Reporte()
        {
            return Query("SELECT usuario, rol FROM usuarios ORDER BY usuario");
        }

        public DataTable Consulta(string nombre)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT usuario, rol FROM usuarios WHERE usuario = @usuario";
            command.Parameters.AddWithValue("@usuario", nombre.Trim());
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static bool Autenticar(string nombre, string clave, out string rol)
        {
            rol = string.Empty;
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrEmpty(clave))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT clave, rol FROM usuarios WHERE usuario = @usuario";
            command.Parameters.AddWithValue("@usuario", nombre.Trim());
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return false;
            }

            string hash = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
            string rolGuardado = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
            if (!PasswordHasher.Verify(clave, hash))
            {
                return false;
            }
            rol = rolGuardado;
            return true;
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
