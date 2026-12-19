using System;
using System.Windows.Forms;
using PuntoDeVenta.Database;
using PuntoDeVenta.Security;

namespace PuntoDeVenta.Forms
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
            FormClosing += (_, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    Application.Exit();
                }
            };
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            lblSesion.Text =
                "Sesión: " + AppSession.UsuarioActual + " (" + AppSession.RolActual + ")";
            usuariosMenuItem.Visible = AppSession.EsAdministrador;
            respaldarMenuItem.Enabled = AppSession.EsAdministrador;
            restaurarMenuItem.Enabled = AppSession.EsAdministrador;
        }

        private void clientesMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new ClientesForm());
        }

        private void proveedoresMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new ProveedoresForm());
        }

        private void articulosMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new ArticulosForm());
        }

        private void usuariosMenuItem_Click(object sender, EventArgs e)
        {
            if (!ExigirAdministrador("Solo un administrador puede gestionar usuarios."))
            {
                return;
            }
            AbrirFormulario(new UsuariosForm());
        }

        private void ventasMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new VentasForm());
        }

        private void respaldarMenuItem_Click(object sender, EventArgs e)
        {
            if (!ExigirAdministrador("Solo un administrador puede respaldar la base de datos."))
            {
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Guardar respaldo",
                Filter = "Archivos SQL (*.sql)|*.sql",
                FileName = "respaldo_bdpymes_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".sql"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                DatabaseBackup.Backup(dialog.FileName);
                Dialogs.Info(this, "Respaldo generado correctamente.");
            }
            catch (Exception ex)
            {
                Dialogs.Error(
                    this,
                    "No se pudo generar el respaldo. Verifica que mysqldump esté en el PATH.\n\n" +
                    ex.Message);
            }
        }

        private void restaurarMenuItem_Click(object sender, EventArgs e)
        {
            if (!ExigirAdministrador("Solo un administrador puede restaurar la base de datos."))
            {
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Elegir respaldo SQL",
                Filter = "Archivos SQL (*.sql)|*.sql"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                this,
                "Se reemplazarán los datos actuales con el archivo seleccionado. ¿Continuar?",
                "Restaurar base de datos",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DatabaseBackup.Restore(dialog.FileName);
                Dialogs.Info(this, "Base de datos restaurada correctamente.");
            }
            catch (Exception ex)
            {
                Dialogs.Error(
                    this,
                    "No se pudo restaurar la base de datos. Verifica que mysql esté en el PATH " +
                    "y que el archivo sea un respaldo válido.\n\n" + ex.Message);
            }
        }

        private void salirMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AbrirFormulario(Form formulario)
        {
            Hide();
            formulario.FormClosed += (_, args) =>
            {
                if (args.CloseReason == CloseReason.UserClosing && !IsDisposed)
                {
                    Show();
                }
            };
            formulario.Show();
        }

        private bool ExigirAdministrador(string mensaje)
        {
            if (AppSession.EsAdministrador)
            {
                return true;
            }
            Dialogs.Warn(this, mensaje);
            return false;
        }
    }
}
