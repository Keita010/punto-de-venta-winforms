using System.Windows.Forms;

namespace PuntoDeVenta.Forms
{
    internal static class GridStyle
    {
        public static void Configurar(
            DataGridView grid,
            params (string Columna, string Encabezado)[] columnas)
        {
            grid.AutoGenerateColumns = true;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = System.Drawing.SystemColors.Window;
            grid.ClearSelection();

            foreach ((string columna, string encabezado) in columnas)
            {
                if (!grid.Columns.Contains(columna))
                {
                    continue;
                }
                grid.Columns[columna].HeaderText = encabezado;
                if (columna is "pcompra" or "pventa" or "existencia"
                    or "stockmin" or "stockmax")
                {
                    grid.Columns[columna].DefaultCellStyle.Format = "N2";
                }
            }
        }
    }
}
