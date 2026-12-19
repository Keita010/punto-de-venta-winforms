using System;
using System.Windows.Forms;
using MySqlConnector;
using PuntoDeVenta.Data;
using PuntoDeVenta.Security;

namespace PuntoDeVenta.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ActiveControl = txtUsuario;
        }

        private void btnAcceder_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;
            if (usuario.Length == 0 || clave.Length == 0)
            {
                Dialogs.Warn(this, "Escribe tu usuario y contraseña.");
                txtUsuario.Focus();
                return;
            }

            try
            {
                if (!Usuario.Autenticar(usuario, clave, out string rol))
                {
                    Dialogs.Warn(this, "Usuario o contraseña incorrectos.");
                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }

                AppSession.Iniciar(usuario, rol);
                txtClave.Clear();
                var menu = new MenuForm();
                menu.FormClosed += (_, _) =>
                {
                    if (!IsDisposed)
                    {
                        Close();
                    }
                };
                Hide();
                menu.Show();
            }
            catch (MySqlException)
            {
                Dialogs.Error(
                    this,
                    "No se pudo conectar con la base de datos. " +
                    "Revisa las variables POS_DB_* y que MySQL esté disponible.");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
