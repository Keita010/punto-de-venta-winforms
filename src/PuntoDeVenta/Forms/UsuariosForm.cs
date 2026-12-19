using System;
using System.Data;
using System.Windows.Forms;
using PuntoDeVenta.Data;
using PuntoDeVenta.Security;

namespace PuntoDeVenta.Forms
{
    public partial class UsuariosForm : Form
    {
        private readonly Usuario _usuario = new();

        public UsuariosForm()
        {
            InitializeComponent();
            cbrol.DropDownStyle = ComboBoxStyle.DropDownList;
            txtusuario.MaxLength = 20;
            txtclave.MaxLength = 100;
        }

        private void UsuariosForm_Load(object sender, EventArgs e)
        {
            if (!AppSession.EsAdministrador)
            {
                Dialogs.Warn(this, "Solo un administrador puede gestionar usuarios.");
                Close();
                return;
            }
            ActualizarTabla();
            PrepararNuevo();
        }

        private void ActualizarTabla()
        {
            dgusuarios.DataSource = _usuario.Reporte();
            GridStyle.Configurar(dgusuarios, ("usuario", "Usuario"), ("rol", "Rol"));
        }

        private void PrepararNuevo()
        {
            txtusuario.Clear();
            txtclave.Clear();
            cbrol.SelectedIndex = 0;
            txtusuario.Enabled = true;
            txtclave.Enabled = false;
            cbrol.Enabled = false;
            btnguardar.Enabled = false;
            btneliminar.Enabled = false;
            ActiveControl = txtusuario;
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgusuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgusuarios.Rows.Count)
            {
                return;
            }
            DataGridViewRow row = dgusuarios.Rows[e.RowIndex];
            txtusuario.Text = row.Cells["usuario"].Value?.ToString() ?? string.Empty;
            cbrol.Text = row.Cells["rol"].Value?.ToString() ?? string.Empty;
            txtclave.Clear();
            txtclave.Enabled = false;
            cbrol.Enabled = false;
            btnguardar.Enabled = false;
            btneliminar.Enabled = true;
        }

        private void txtusuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Escape)
            {
                Close();
                return;
            }
            if (e.KeyChar != (char)Keys.Enter)
            {
                return;
            }

            string nombre = txtusuario.Text.Trim();
            if (nombre.Length == 0)
            {
                return;
            }
            try
            {
                DataTable data = _usuario.Consulta(nombre);
                if (data.Rows.Count > 0)
                {
                    cbrol.Text = data.Rows[0]["rol"].ToString();
                    txtclave.Clear();
                    txtclave.Enabled = false;
                    cbrol.Enabled = false;
                    btnguardar.Enabled = false;
                    btneliminar.Enabled = true;
                }
                else
                {
                    txtclave.Clear();
                    cbrol.SelectedIndex = 0;
                    txtclave.Enabled = true;
                    cbrol.Enabled = true;
                    btnguardar.Enabled = true;
                    btneliminar.Enabled = false;
                    txtclave.Focus();
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el usuario.", ex);
            }
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            string nombre = txtusuario.Text.Trim();
            string clave = txtclave.Text;
            string rol = cbrol.Text.Trim();
            if (nombre.Length == 0 || clave.Length == 0 || rol.Length == 0)
            {
                Dialogs.Error(this, "Escribe el usuario, la contraseña y selecciona un rol.");
                return;
            }
            if (clave.Length < 8)
            {
                Dialogs.Error(this, "La contraseña debe tener al menos 8 caracteres.");
                txtclave.Focus();
                return;
            }

            try
            {
                if (_usuario.Existe(nombre))
                {
                    Dialogs.Warn(this, "El usuario ya existe.");
                    return;
                }
                var nuevo = new Usuario { Nombre = nombre, Clave = clave, Rol = rol };
                if (nuevo.Guardar())
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Usuario creado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo crear el usuario.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo crear el usuario.", ex);
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            string nombre = txtusuario.Text.Trim();
            if (nombre.Length == 0)
            {
                return;
            }
            if (string.Equals(nombre, AppSession.UsuarioActual, StringComparison.OrdinalIgnoreCase))
            {
                Dialogs.Warn(this, "No puedes eliminar el usuario con el que iniciaste sesión.");
                return;
            }

            try
            {
                DataTable data = _usuario.Consulta(nombre);
                string rol = data.Rows.Count > 0 ? data.Rows[0]["rol"].ToString() : string.Empty;
                if (string.Equals(rol, "ADMINISTRADOR", StringComparison.OrdinalIgnoreCase)
                    && _usuario.ContarAdministradores() <= 1)
                {
                    Dialogs.Warn(this, "Debe quedar al menos un administrador.");
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    this,
                    "¿Eliminar al usuario " + nombre + "?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                if (_usuario.Eliminar(nombre))
                {
                    ActualizarTabla();
                    Dialogs.Info(this, "Usuario eliminado.");
                    PrepararNuevo();
                }
                else
                {
                    Dialogs.Error(this, "No se pudo eliminar el usuario.");
                }
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo eliminar el usuario.", ex);
            }
        }
    }
}
