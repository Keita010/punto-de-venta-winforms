namespace PuntoDeVenta.Forms
{
    partial class MenuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.catalogosMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proveedoresMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.catalogosSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.articulosMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usuariosMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ventasMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.utilidadesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.respaldarMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.restaurarMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblSesion = new System.Windows.Forms.Label();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.picMarca = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMarca)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.catalogosMenuItem,
                this.ventasMenuItem,
                this.utilidadesMenuItem,
                this.salirMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(969, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // catalogosMenuItem
            // 
            this.catalogosMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.clientesMenuItem,
                this.proveedoresMenuItem,
                this.catalogosSeparator,
                this.articulosMenuItem,
                this.usuariosMenuItem});
            this.catalogosMenuItem.Name = "catalogosMenuItem";
            this.catalogosMenuItem.Size = new System.Drawing.Size(85, 20);
            this.catalogosMenuItem.Text = "&CATÁLOGOS";
            // 
            // clientesMenuItem
            // 
            this.clientesMenuItem.Name = "clientesMenuItem";
            this.clientesMenuItem.Size = new System.Drawing.Size(152, 22);
            this.clientesMenuItem.Text = "&Clientes";
            this.clientesMenuItem.Click += new System.EventHandler(this.clientesMenuItem_Click);
            // 
            // proveedoresMenuItem
            // 
            this.proveedoresMenuItem.Name = "proveedoresMenuItem";
            this.proveedoresMenuItem.Size = new System.Drawing.Size(152, 22);
            this.proveedoresMenuItem.Text = "&Proveedores";
            this.proveedoresMenuItem.Click += new System.EventHandler(this.proveedoresMenuItem_Click);
            // 
            // catalogosSeparator
            // 
            this.catalogosSeparator.Name = "catalogosSeparator";
            this.catalogosSeparator.Size = new System.Drawing.Size(149, 6);
            // 
            // articulosMenuItem
            // 
            this.articulosMenuItem.Name = "articulosMenuItem";
            this.articulosMenuItem.Size = new System.Drawing.Size(152, 22);
            this.articulosMenuItem.Text = "&Artículos";
            this.articulosMenuItem.Click += new System.EventHandler(this.articulosMenuItem_Click);
            // 
            // usuariosMenuItem
            // 
            this.usuariosMenuItem.Name = "usuariosMenuItem";
            this.usuariosMenuItem.Size = new System.Drawing.Size(152, 22);
            this.usuariosMenuItem.Text = "&Usuarios";
            this.usuariosMenuItem.Click += new System.EventHandler(this.usuariosMenuItem_Click);
            // 
            // ventasMenuItem
            // 
            this.ventasMenuItem.Name = "ventasMenuItem";
            this.ventasMenuItem.Size = new System.Drawing.Size(84, 20);
            this.ventasMenuItem.Text = "&VENTAS";
            this.ventasMenuItem.Click += new System.EventHandler(this.ventasMenuItem_Click);
            // 
            // utilidadesMenuItem
            // 
            this.utilidadesMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.respaldarMenuItem,
                this.restaurarMenuItem});
            this.utilidadesMenuItem.Name = "utilidadesMenuItem";
            this.utilidadesMenuItem.Size = new System.Drawing.Size(88, 20);
            this.utilidadesMenuItem.Text = "&UTILIDADES";
            // 
            // respaldarMenuItem
            // 
            this.respaldarMenuItem.Name = "respaldarMenuItem";
            this.respaldarMenuItem.Size = new System.Drawing.Size(180, 22);
            this.respaldarMenuItem.Text = "Respaldar BD";
            this.respaldarMenuItem.Click += new System.EventHandler(this.respaldarMenuItem_Click);
            // 
            // restaurarMenuItem
            // 
            this.restaurarMenuItem.Name = "restaurarMenuItem";
            this.restaurarMenuItem.Size = new System.Drawing.Size(180, 22);
            this.restaurarMenuItem.Text = "Restaurar BD";
            this.restaurarMenuItem.Click += new System.EventHandler(this.restaurarMenuItem_Click);
            // 
            // salirMenuItem
            // 
            this.salirMenuItem.Name = "salirMenuItem";
            this.salirMenuItem.Size = new System.Drawing.Size(49, 20);
            this.salirMenuItem.Text = "&SALIR";
            this.salirMenuItem.Click += new System.EventHandler(this.salirMenuItem_Click);
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(15, 62, 110);
            this.lblBienvenida.Location = new System.Drawing.Point(32, 60);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(330, 32);
            this.lblBienvenida.TabIndex = 1;
            this.lblBienvenida.Text = "Bienvenido a Punto de Venta";
            // 
            // lblSesion
            // 
            this.lblSesion.AutoSize = true;
            this.lblSesion.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSesion.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.lblSesion.Location = new System.Drawing.Point(36, 108);
            this.lblSesion.Name = "lblSesion";
            this.lblSesion.Size = new System.Drawing.Size(120, 20);
            this.lblSesion.TabIndex = 2;
            this.lblSesion.Text = "Sesión:";
            // 
            // lblAyuda
            // 
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblAyuda.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblAyuda.Location = new System.Drawing.Point(36, 140);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Size = new System.Drawing.Size(420, 19);
            this.lblAyuda.TabIndex = 3;
            this.lblAyuda.Text = "Selecciona una opción del menú superior para comenzar.";
            // 
            // picMarca
            // 
            this.picMarca.Image = global::PuntoDeVenta.Properties.Resources.login;
            this.picMarca.Location = new System.Drawing.Point(36, 188);
            this.picMarca.Name = "picMarca";
            this.picMarca.Size = new System.Drawing.Size(336, 226);
            this.picMarca.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMarca.TabIndex = 4;
            this.picMarca.TabStop = false;
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(969, 491);
            this.Controls.Add(this.picMarca);
            this.Controls.Add(this.lblAyuda);
            this.Controls.Add(this.lblSesion);
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Punto de Venta - Menú principal";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMarca)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem catalogosMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem proveedoresMenuItem;
        private System.Windows.Forms.ToolStripSeparator catalogosSeparator;
        private System.Windows.Forms.ToolStripMenuItem articulosMenuItem;
        private System.Windows.Forms.ToolStripMenuItem usuariosMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ventasMenuItem;
        private System.Windows.Forms.ToolStripMenuItem utilidadesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem respaldarMenuItem;
        private System.Windows.Forms.ToolStripMenuItem restaurarMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirMenuItem;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblSesion;
        private System.Windows.Forms.Label lblAyuda;
        private System.Windows.Forms.PictureBox picMarca;
    }
}
