using System;
using System.Data;
using System.Windows.Forms;
using PuntoDeVenta.Data;

namespace PuntoDeVenta.Forms
{
    public partial class ArticulosForm : Form
    {
        private readonly Articulo _articulo = new();

        public ArticulosForm()
        {
            InitializeComponent();
            txtcodigo.MaxLength = 20;
            txtdescripcion.MaxLength = 80;
            txtcodproveedor.MaxLength = 9;
        }

        private void ArticulosForm_Load(object sender, EventArgs e)
        {
            ActualizarTabla();
            PrepararNuevo();
        }

        private void ActualizarTabla()
        {
            dgarticulos.DataSource = _articulo.Reporte();
            GridStyle.Configurar(
                dgarticulos,
                ("codigo", "Código"),
                ("descripcion", "Descripción"),
                ("codproveedor", "Proveedor"),
                ("pcompra", "P. compra"),
                ("pventa", "P. venta"),
                ("existencia", "Existencia"),
                ("stockmin", "Stock mín."),
                ("stockmax", "Stock máx."));
        }

        private void PrepararNuevo()
        {
            LimpiarCampos();
            txtcodigo.Enabled = true;
            txtcodigo.Text = FolioService.Siguiente("articulos").ToString();
            HabilitarCampos(true);
            btnguardar.Enabled = true;
            btnmodificar.Enabled = false;
            btneliminar.Enabled = false;
            ActiveControl = txtdescripcion;
        }

        private bool TryLeerArticulo(out Articulo articulo)
        {
            articulo = null;
            if (string.IsNullOrWhiteSpace(txtcodigo.Text)
                || string.IsNullOrWhiteSpace(txtdescripcion.Text))
            {
                MostrarValidacion("El código y la descripción son obligatorios.");
                return false;
            }

            if (!FormInput.TryParseDecimal(txtpccompra.Text, out decimal precioCompra)
                || !FormInput.TryParseDecimal(txtpcventa.Text, out decimal precioVenta)
                || !FormInput.TryParseDecimal(txtexistencia.Text, out decimal existencia)
                || !FormInput.TryParseDecimal(txtminimo.Text, out decimal stockMinimo)
                || !FormInput.TryParseDecimal(txtmaximo.Text, out decimal stockMaximo))
            {
                MostrarValidacion("Revisa los precios, la existencia y los stocks.");
                return false;
            }

            if (precioCompra < 0
                || precioVenta < 0
                || existencia < 0
                || stockMinimo < 0
                || stockMaximo < 0)
            {
                MostrarValidacion("Los precios y las existencias no pueden ser negativos.");
                return false;
            }
            if (stockMaximo < stockMinimo)
            {
                MostrarValidacion("El stock máximo debe ser mayor o igual al stock mínimo.");
                return false;
            }

            int codProveedor = 0;
            if (!string.IsNullOrWhiteSpace(txtcodproveedor.Text)
                && !int.TryParse(txtcodproveedor.Text.Trim(), out codProveedor))
            {
                MostrarValidacion("El código de proveedor debe ser numérico.");
                return false;
            }

            articulo = new Articulo
            {
                Codigo = txtcodigo.Text.Trim(),
                Descripcion = txtdescripcion.Text.Trim(),
                PrecioCompra = precioCompra,
                PrecioVenta = precioVenta,
                Existencia = existencia,
                StockMinimo = stockMinimo,
                StockMaximo = stockMaximo,
                CodProveedor = codProveedor
            };
            return true;
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            if (!TryLeerArticulo(out Articulo articulo))
            {
                return;
            }
            try
            {
                if (articulo.Guardar())
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Artículo guardado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo guardar el artículo.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar el artículo.", ex);
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            if (!TryLeerArticulo(out Articulo articulo))
            {
                return;
            }
            try
            {
                if (articulo.Modificar())
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Artículo modificado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo modificar el artículo.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo modificar el artículo.", ex);
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            string codigo = txtcodigo.Text.Trim();
            if (codigo.Length == 0)
            {
                return;
            }
            try
            {
                if (_articulo.Eliminar(codigo))
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Artículo eliminado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo eliminar el artículo.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar el artículo.", ex);
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgarticulos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgarticulos.Rows.Count)
            {
                return;
            }
            DataGridViewRow row = dgarticulos.Rows[e.RowIndex];
            txtcodigo.Text = ValorCelda(row, "codigo");
            txtdescripcion.Text = ValorCelda(row, "descripcion");
            txtcodproveedor.Text = ValorCelda(row, "codproveedor");
            txtpccompra.Text = ValorCelda(row, "pcompra");
            txtpcventa.Text = ValorCelda(row, "pventa");
            txtexistencia.Text = ValorCelda(row, "existencia");
            txtminimo.Text = ValorCelda(row, "stockmin");
            txtmaximo.Text = ValorCelda(row, "stockmax");
            txtcodigo.Enabled = false;
            HabilitarCampos(true);
            btnguardar.Enabled = false;
            btnmodificar.Enabled = true;
            btneliminar.Enabled = true;
            txtdescripcion.Focus();
        }

        private void dgarticulos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ActualizarTabla();
        }

        private void txtcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
            if (e.KeyChar != (char)Keys.Enter || string.IsNullOrWhiteSpace(txtcodigo.Text))
            {
                return;
            }
            try
            {
                DataTable data = _articulo.Consulta(txtcodigo.Text.Trim());
                if (data.Rows.Count > 0)
                {
                    DataRow row = data.Rows[0];
                    txtdescripcion.Text = row["descripcion"].ToString();
                    txtcodproveedor.Text = row["codproveedor"].ToString();
                    txtpccompra.Text = row["pcompra"].ToString();
                    txtpcventa.Text = row["pventa"].ToString();
                    txtexistencia.Text = row["existencia"].ToString();
                    txtminimo.Text = row["stockmin"].ToString();
                    txtmaximo.Text = row["stockmax"].ToString();
                    txtcodigo.Enabled = false;
                    btnguardar.Enabled = false;
                    btnmodificar.Enabled = true;
                    btneliminar.Enabled = true;
                }
                else
                {
                    LimpiarCamposArticulo();
                    btnguardar.Enabled = true;
                    btnmodificar.Enabled = false;
                    btneliminar.Enabled = false;
                }
                HabilitarCampos(true);
                txtdescripcion.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el artículo.", ex);
            }
        }

        private void txtdescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtcodproveedor.Focus();
            }
        }

        private void txtcodproveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtpccompra.Focus();
            }
        }

        private void txtpccompra_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, txtpccompra);
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtpcventa.Focus();
            }
        }

        private void txtpcventa_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, txtpcventa);
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtexistencia.Focus();
            }
        }

        private void txtexistencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, txtexistencia);
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtminimo.Focus();
            }
        }

        private void txtminimo_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, txtminimo);
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtmaximo.Focus();
            }
        }

        private void txtmaximo_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, txtmaximo);
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (btnmodificar.Enabled)
                {
                    btnmodificar.Focus();
                }
                else
                {
                    btnguardar.Focus();
                }
            }
        }

        private void LimpiarCampos()
        {
            txtcodigo.Clear();
            LimpiarCamposArticulo();
        }

        private void LimpiarCamposArticulo()
        {
            txtdescripcion.Clear();
            txtcodproveedor.Clear();
            txtpccompra.Clear();
            txtpcventa.Clear();
            txtexistencia.Clear();
            txtminimo.Clear();
            txtmaximo.Clear();
        }

        private void HabilitarCampos(bool habilitados)
        {
            txtdescripcion.Enabled = habilitados;
            txtcodproveedor.Enabled = habilitados;
            txtpccompra.Enabled = habilitados;
            txtpcventa.Enabled = habilitados;
            txtexistencia.Enabled = habilitados;
            txtminimo.Enabled = habilitados;
            txtmaximo.Enabled = habilitados;
        }

        private static string ValorCelda(DataGridViewRow row, string columnName)
        {
            return row.Cells[columnName].Value?.ToString() ?? string.Empty;
        }

        private void MostrarValidacion(string mensaje)
        {
            Dialogs.Error(this, mensaje);
        }
    }
}
