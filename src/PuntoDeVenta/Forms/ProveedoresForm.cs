using System;
using System.Data;
using System.Windows.Forms;
using PuntoDeVenta.Data;

namespace PuntoDeVenta.Forms
{
    public partial class ProveedoresForm : Form
    {
        private readonly Proveedor _proveedor = new();

        public ProveedoresForm()
        {
            InitializeComponent();
            txtcodigo.MaxLength = 10;
            txtrfc.MaxLength = 15;
            txtnombre.MaxLength = 60;
            txtdireccion.MaxLength = 60;
            txttelefono.MaxLength = 10;
            txtemail.MaxLength = 60;
        }

        private void ProveedoresForm_Load(object sender, EventArgs e)
        {
            ActualizarTabla();
            PrepararNuevo();
        }

        private void ActualizarTabla()
        {
            dgproveedores.DataSource = _proveedor.Reporte();
            GridStyle.Configurar(
                dgproveedores,
                ("codigo", "Código"),
                ("rfc", "RFC"),
                ("nombre", "Nombre"),
                ("direccion", "Dirección"),
                ("telefono", "Teléfono"),
                ("email", "Correo"));
        }

        private void PrepararNuevo()
        {
            LimpiarCampos();
            txtcodigo.Enabled = true;
            txtcodigo.Text = FolioService.Siguiente("proveedores").ToString();
            HabilitarCampos(true);
            btnguardar.Enabled = true;
            btnmodificar.Enabled = false;
            btneliminar.Enabled = false;
            ActiveControl = txtrfc;
        }

        private bool TryLeerProveedor(out Proveedor proveedor)
        {
            proveedor = null;
            if (!int.TryParse(txtcodigo.Text.Trim(), out int codigo) || codigo <= 0)
            {
                MostrarValidacion("El código debe ser un número entero mayor que cero.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtrfc.Text)
                || string.IsNullOrWhiteSpace(txtnombre.Text)
                || string.IsNullOrWhiteSpace(txtdireccion.Text)
                || string.IsNullOrWhiteSpace(txttelefono.Text)
                || string.IsNullOrWhiteSpace(txtemail.Text))
            {
                MostrarValidacion("Completa todos los campos antes de guardar.");
                return false;
            }

            proveedor = new Proveedor
            {
                Codigo = codigo,
                Rfc = txtrfc.Text.Trim(),
                Nombre = txtnombre.Text.Trim(),
                Direccion = txtdireccion.Text.Trim(),
                Telefono = txttelefono.Text.Trim(),
                Email = txtemail.Text.Trim()
            };
            return true;
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            if (!TryLeerProveedor(out Proveedor proveedor))
            {
                return;
            }
            try
            {
                if (proveedor.Guardar())
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Proveedor guardado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo guardar el proveedor.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo guardar el proveedor.", ex);
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            if (!TryLeerProveedor(out Proveedor proveedor))
            {
                return;
            }
            try
            {
                if (proveedor.Modificar())
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Proveedor modificado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo modificar el proveedor.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo modificar el proveedor.", ex);
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtcodigo.Text.Trim(), out int codigo) || codigo <= 0)
            {
                return;
            }
            try
            {
                if (_proveedor.Eliminar(codigo))
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Proveedor eliminado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo eliminar el proveedor.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar el proveedor.", ex);
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgproveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgproveedores.Rows.Count)
            {
                return;
            }
            DataGridViewRow row = dgproveedores.Rows[e.RowIndex];
            txtcodigo.Text = ValorCelda(row, "codigo");
            txtrfc.Text = ValorCelda(row, "rfc");
            txtnombre.Text = ValorCelda(row, "nombre");
            txtdireccion.Text = ValorCelda(row, "direccion");
            txttelefono.Text = ValorCelda(row, "telefono");
            txtemail.Text = ValorCelda(row, "email");
            txtcodigo.Enabled = false;
            btnguardar.Enabled = false;
            btnmodificar.Enabled = true;
            btneliminar.Enabled = true;
            HabilitarCampos(true);
            txtrfc.Focus();
        }

        private void txtcodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
            if (e.KeyChar != (char)Keys.Enter
                || !int.TryParse(txtcodigo.Text.Trim(), out int codigo)
                || codigo <= 0)
            {
                return;
            }
            try
            {
                DataTable data = _proveedor.Consulta(codigo);
                if (data.Rows.Count > 0)
                {
                    DataRow row = data.Rows[0];
                    txtrfc.Text = row["rfc"].ToString();
                    txtnombre.Text = row["nombre"].ToString();
                    txtdireccion.Text = row["direccion"].ToString();
                    txttelefono.Text = row["telefono"].ToString();
                    txtemail.Text = row["email"].ToString();
                    txtcodigo.Enabled = false;
                    btnguardar.Enabled = false;
                    btnmodificar.Enabled = true;
                    btneliminar.Enabled = true;
                }
                else
                {
                    txtrfc.Clear();
                    txtnombre.Clear();
                    txtdireccion.Clear();
                    txttelefono.Clear();
                    txtemail.Clear();
                    btnguardar.Enabled = true;
                    btnmodificar.Enabled = false;
                    btneliminar.Enabled = false;
                }
                HabilitarCampos(true);
                txtrfc.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el proveedor.", ex);
            }
        }

        private void txtrfc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtnombre.Focus();
            }
        }

        private void txtnombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtdireccion.Focus();
            }
        }

        private void txtdireccion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txttelefono.Focus();
            }
        }

        private void txttelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtemail.Focus();
            }
        }

        private void txtemail_KeyPress(object sender, KeyPressEventArgs e)
        {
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
            txtrfc.Clear();
            txtnombre.Clear();
            txtdireccion.Clear();
            txttelefono.Clear();
            txtemail.Clear();
        }

        private void HabilitarCampos(bool habilitados)
        {
            txtrfc.Enabled = habilitados;
            txtnombre.Enabled = habilitados;
            txtdireccion.Enabled = habilitados;
            txttelefono.Enabled = habilitados;
            txtemail.Enabled = habilitados;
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
