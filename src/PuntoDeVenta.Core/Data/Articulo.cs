using System.Data;
using MySqlConnector;
using PuntoDeVenta.Database;

namespace PuntoDeVenta.Data
{
    public sealed class Articulo
    {
        public string Codigo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal Existencia { get; set; }
        public decimal StockMinimo { get; set; }
        public decimal StockMaximo { get; set; }
        public int CodProveedor { get; set; }

        public bool Guardar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO articulos
                    (codigo, descripcion, pcompra, pventa,
                     existencia, stockmin, stockmax, codproveedor)
                VALUES
                    (@codigo, @descripcion, @pcompra, @pventa,
                     @existencia, @stockmin, @stockmax, @codproveedor)
                """;
            AddParameters(command);
            return command.ExecuteNonQuery() > 0;
        }

        public bool Eliminar(string codigo)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM articulos WHERE codigo = @codigo";
            command.Parameters.AddWithValue("@codigo", codigo);
            return command.ExecuteNonQuery() > 0;
        }

        public bool Modificar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE articulos
                SET descripcion = @descripcion, pcompra = @pcompra, pventa = @pventa,
                    existencia = @existencia, stockmin = @stockmin, stockmax = @stockmax,
                    codproveedor = @codproveedor
                WHERE codigo = @codigo
                """;
            AddParameters(command);
            return command.ExecuteNonQuery() > 0;
        }

        public DataTable Reporte()
        {
            return Query(
                "SELECT codigo, descripcion, codproveedor, pcompra, pventa, " +
                "existencia, stockmin, stockmax FROM articulos ORDER BY codigo");
        }

        public DataTable Consulta(string codigo)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT codigo, descripcion, codproveedor, pcompra, pventa,
                       existencia, stockmin, stockmax
                FROM articulos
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
            command.Parameters.AddWithValue("@descripcion", Descripcion);
            command.Parameters.AddWithValue("@pcompra", PrecioCompra);
            command.Parameters.AddWithValue("@pventa", PrecioVenta);
            command.Parameters.AddWithValue("@existencia", Existencia);
            command.Parameters.AddWithValue("@stockmin", StockMinimo);
            command.Parameters.AddWithValue("@stockmax", StockMaximo);
            command.Parameters.AddWithValue("@codproveedor", CodProveedor);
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
