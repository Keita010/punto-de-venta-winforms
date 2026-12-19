namespace PuntoDeVenta.Forms
{
    partial class VentasForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbCliente = new System.Windows.Forms.GroupBox();
            this.txttelefono = new System.Windows.Forms.TextBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.txtcodcliente = new System.Windows.Forms.TextBox();
            this.lblhora = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblfecha = new System.Windows.Forms.Label();
            this.lblfolio = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbVenta = new System.Windows.Forms.GroupBox();
            this.lbtotal = new System.Windows.Forms.ListBox();
            this.lbprecio = new System.Windows.Forms.ListBox();
            this.lbdescripcion = new System.Windows.Forms.ListBox();
            this.lbcantidad = new System.Windows.Forms.ListBox();
            this.lbcodigo = new System.Windows.Forms.ListBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtcodarticulo = new System.Windows.Forms.TextBox();
            this.txtdescripcion = new System.Windows.Forms.TextBox();
            this.txtpventa = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtcantidad = new System.Windows.Forms.TextBox();
            this.gbtotales = new System.Windows.Forms.GroupBox();
            this.btnnocredito = new System.Windows.Forms.Button();
            this.btncredito = new System.Windows.Forms.Button();
            this.lblcambio = new System.Windows.Forms.Label();
            this.lblnetoapagar = new System.Windows.Forms.Label();
            this.lblsupago = new System.Windows.Forms.Label();
            this.labelcambio = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lbliva = new System.Windows.Forms.Label();
            this.lblsubtotal = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.txtsupago = new System.Windows.Forms.TextBox();
            this.pbfachada = new System.Windows.Forms.PictureBox();
            this.gbCliente.SuspendLayout();
            this.gbVenta.SuspendLayout();
            this.gbtotales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbfachada)).BeginInit();
            this.SuspendLayout();
            // 
            // gbCliente
            // 
            this.gbCliente.BackColor = System.Drawing.Color.PowderBlue;
            this.gbCliente.Controls.Add(this.txttelefono);
            this.gbCliente.Controls.Add(this.txtnombre);
            this.gbCliente.Controls.Add(this.txtcodcliente);
            this.gbCliente.Controls.Add(this.lblhora);
            this.gbCliente.Controls.Add(this.label15);
            this.gbCliente.Controls.Add(this.lblfecha);
            this.gbCliente.Controls.Add(this.lblfolio);
            this.gbCliente.Controls.Add(this.label14);
            this.gbCliente.Controls.Add(this.label13);
            this.gbCliente.Controls.Add(this.label3);
            this.gbCliente.Controls.Add(this.label2);
            this.gbCliente.Controls.Add(this.label1);
            this.gbCliente.Location = new System.Drawing.Point(11, 11);
            this.gbCliente.Name = "gbCliente";
            this.gbCliente.Size = new System.Drawing.Size(692, 87);
            this.gbCliente.TabIndex = 0;
            this.gbCliente.TabStop = false;
            this.gbCliente.Text = "Datos del Cliente";
            // 
            // txttelefono
            // 
            this.txttelefono.Enabled = false;
            this.txttelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttelefono.Location = new System.Drawing.Point(366, 44);
            this.txttelefono.Name = "txttelefono";
            this.txttelefono.Size = new System.Drawing.Size(137, 29);
            this.txttelefono.TabIndex = 2;
            // 
            // txtnombre
            // 
            this.txtnombre.Enabled = false;
            this.txtnombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnombre.Location = new System.Drawing.Point(97, 44);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(263, 29);
            this.txtnombre.TabIndex = 1;
            // 
            // txtcodcliente
            // 
            this.txtcodcliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcodcliente.Location = new System.Drawing.Point(17, 44);
            this.txtcodcliente.Name = "txtcodcliente";
            this.txtcodcliente.Size = new System.Drawing.Size(74, 29);
            this.txtcodcliente.TabIndex = 0;
            this.txtcodcliente.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcodcliente_KeyPress);
            // 
            // lblhora
            // 
            this.lblhora.AutoSize = true;
            this.lblhora.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblhora.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblhora.Location = new System.Drawing.Point(572, 58);
            this.lblhora.Name = "lblhora";
            this.lblhora.Size = new System.Drawing.Size(60, 24);
            this.lblhora.TabIndex = 0;
            this.lblhora.Text = "10:10";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(510, 58);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(61, 24);
            this.label15.TabIndex = 0;
            this.label15.Text = "Hora:";
            // 
            // lblfecha
            // 
            this.lblfecha.AutoSize = true;
            this.lblfecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfecha.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblfecha.Location = new System.Drawing.Point(572, 34);
            this.lblfecha.Name = "lblfecha";
            this.lblfecha.Size = new System.Drawing.Size(110, 24);
            this.lblfecha.TabIndex = 0;
            this.lblfecha.Text = "12/12/2024";
            // 
            // lblfolio
            // 
            this.lblfolio.AutoSize = true;
            this.lblfolio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfolio.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblfolio.Location = new System.Drawing.Point(572, 10);
            this.lblfolio.Name = "lblfolio";
            this.lblfolio.Size = new System.Drawing.Size(21, 24);
            this.lblfolio.TabIndex = 0;
            this.lblfolio.Text = "0";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(496, 34);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(75, 24);
            this.label14.TabIndex = 0;
            this.label14.Text = "Fecha:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(508, 10);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(63, 24);
            this.label13.TabIndex = 0;
            this.label13.Text = "Folio:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(362, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 24);
            this.label3.TabIndex = 0;
            this.label3.Text = "Teléfono";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(97, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 24);
            this.label2.TabIndex = 0;
            this.label2.Text = "Cliente";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(14, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código";
            // 
            // gbVenta
            // 
            this.gbVenta.Controls.Add(this.lbtotal);
            this.gbVenta.Controls.Add(this.lbprecio);
            this.gbVenta.Controls.Add(this.lbdescripcion);
            this.gbVenta.Controls.Add(this.lbcantidad);
            this.gbVenta.Controls.Add(this.lbcodigo);
            this.gbVenta.Controls.Add(this.label8);
            this.gbVenta.Controls.Add(this.label7);
            this.gbVenta.Controls.Add(this.label6);
            this.gbVenta.Controls.Add(this.label5);
            this.gbVenta.Controls.Add(this.label4);
            this.gbVenta.Location = new System.Drawing.Point(12, 104);
            this.gbVenta.Name = "gbVenta";
            this.gbVenta.Size = new System.Drawing.Size(691, 271);
            this.gbVenta.TabIndex = 9;
            this.gbVenta.TabStop = false;
            this.gbVenta.Text = "Venta Actual";
            // 
            // lbtotal
            // 
            this.lbtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbtotal.FormatString = "C2";
            this.lbtotal.FormattingEnabled = true;
            this.lbtotal.ItemHeight = 24;
            this.lbtotal.Location = new System.Drawing.Point(593, 43);
            this.lbtotal.Name = "lbtotal";
            this.lbtotal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbtotal.Size = new System.Drawing.Size(90, 220);
            this.lbtotal.TabIndex = 15;
            // 
            // lbprecio
            // 
            this.lbprecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbprecio.FormatString = "C2";
            this.lbprecio.FormattingEnabled = true;
            this.lbprecio.ItemHeight = 24;
            this.lbprecio.Location = new System.Drawing.Point(508, 43);
            this.lbprecio.Name = "lbprecio";
            this.lbprecio.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbprecio.Size = new System.Drawing.Size(79, 220);
            this.lbprecio.TabIndex = 14;
            // 
            // lbdescripcion
            // 
            this.lbdescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbdescripcion.FormattingEnabled = true;
            this.lbdescripcion.ItemHeight = 24;
            this.lbdescripcion.Location = new System.Drawing.Point(219, 43);
            this.lbdescripcion.Name = "lbdescripcion";
            this.lbdescripcion.Size = new System.Drawing.Size(283, 220);
            this.lbdescripcion.TabIndex = 13;
            // 
            // lbcantidad
            // 
            this.lbcantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbcantidad.FormattingEnabled = true;
            this.lbcantidad.ItemHeight = 24;
            this.lbcantidad.Location = new System.Drawing.Point(130, 43);
            this.lbcantidad.Name = "lbcantidad";
            this.lbcantidad.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbcantidad.Size = new System.Drawing.Size(85, 220);
            this.lbcantidad.TabIndex = 23;
            // 
            // lbcodigo
            // 
            this.lbcodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbcodigo.FormattingEnabled = true;
            this.lbcodigo.ItemHeight = 24;
            this.lbcodigo.Location = new System.Drawing.Point(13, 43);
            this.lbcodigo.Name = "lbcodigo";
            this.lbcodigo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbcodigo.Size = new System.Drawing.Size(113, 220);
            this.lbcodigo.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(593, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 24);
            this.label8.TabIndex = 0;
            this.label8.Text = "Total";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(510, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 24);
            this.label7.TabIndex = 0;
            this.label7.Text = "Precio";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(221, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 24);
            this.label6.TabIndex = 0;
            this.label6.Text = "Descripción";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(126, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 24);
            this.label5.TabIndex = 0;
            this.label5.Text = "Cantidad";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(13, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "Código";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(25, 378);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 24);
            this.label9.TabIndex = 0;
            this.label9.Text = "Código";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(161, 378);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(121, 24);
            this.label10.TabIndex = 0;
            this.label10.Text = "Descripción";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(490, 377);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(70, 24);
            this.label11.TabIndex = 0;
            this.label11.Text = "Precio";
            // 
            // txtcodarticulo
            // 
            this.txtcodarticulo.Enabled = false;
            this.txtcodarticulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcodarticulo.Location = new System.Drawing.Point(28, 404);
            this.txtcodarticulo.Name = "txtcodarticulo";
            this.txtcodarticulo.Size = new System.Drawing.Size(131, 29);
            this.txtcodarticulo.TabIndex = 3;
            this.txtcodarticulo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcodarticulo_KeyPress);
            // 
            // txtdescripcion
            // 
            this.txtdescripcion.Enabled = false;
            this.txtdescripcion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdescripcion.Location = new System.Drawing.Point(165, 404);
            this.txtdescripcion.Name = "txtdescripcion";
            this.txtdescripcion.Size = new System.Drawing.Size(323, 29);
            this.txtdescripcion.TabIndex = 4;
            // 
            // txtpventa
            // 
            this.txtpventa.Enabled = false;
            this.txtpventa.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpventa.Location = new System.Drawing.Point(494, 404);
            this.txtpventa.Name = "txtpventa";
            this.txtpventa.Size = new System.Drawing.Size(115, 29);
            this.txtpventa.TabIndex = 5;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(611, 377);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(92, 24);
            this.label12.TabIndex = 0;
            this.label12.Text = "Cantidad";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label16.Location = new System.Drawing.Point(25, 436);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(148, 16);
            this.label16.TabIndex = 0;
            this.label16.Text = "Esc=Terminar Venta";
            // 
            // txtcantidad
            // 
            this.txtcantidad.Enabled = false;
            this.txtcantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcantidad.Location = new System.Drawing.Point(615, 404);
            this.txtcantidad.Name = "txtcantidad";
            this.txtcantidad.Size = new System.Drawing.Size(124, 29);
            this.txtcantidad.TabIndex = 6;
            this.txtcantidad.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtcantidad_KeyPress);
            // 
            // gbtotales
            // 
            this.gbtotales.BackColor = System.Drawing.SystemColors.Control;
            this.gbtotales.Controls.Add(this.btnnocredito);
            this.gbtotales.Controls.Add(this.btncredito);
            this.gbtotales.Controls.Add(this.lblcambio);
            this.gbtotales.Controls.Add(this.lblnetoapagar);
            this.gbtotales.Controls.Add(this.lblsupago);
            this.gbtotales.Controls.Add(this.labelcambio);
            this.gbtotales.Controls.Add(this.label18);
            this.gbtotales.Controls.Add(this.lbliva);
            this.gbtotales.Controls.Add(this.lblsubtotal);
            this.gbtotales.Controls.Add(this.label21);
            this.gbtotales.Controls.Add(this.label22);
            this.gbtotales.Controls.Add(this.txtsupago);
            this.gbtotales.Location = new System.Drawing.Point(721, 11);
            this.gbtotales.Name = "gbtotales";
            this.gbtotales.Size = new System.Drawing.Size(291, 364);
            this.gbtotales.TabIndex = 16;
            this.gbtotales.TabStop = false;
            this.gbtotales.Visible = false;
            // 
            // btnnocredito
            // 
            this.btnnocredito.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnocredito.Location = new System.Drawing.Point(198, 274);
            this.btnnocredito.Name = "btnnocredito";
            this.btnnocredito.Size = new System.Drawing.Size(87, 55);
            this.btnnocredito.TabIndex = 26;
            this.btnnocredito.Text = "No Crédito";
            this.btnnocredito.UseVisualStyleBackColor = true;
            this.btnnocredito.Visible = false;
            this.btnnocredito.Click += new System.EventHandler(this.btnnocredito_Click);
            // 
            // btncredito
            // 
            this.btncredito.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncredito.Location = new System.Drawing.Point(13, 274);
            this.btncredito.Name = "btncredito";
            this.btncredito.Size = new System.Drawing.Size(178, 55);
            this.btncredito.TabIndex = 26;
            this.btncredito.Text = "-";
            this.btncredito.UseVisualStyleBackColor = true;
            this.btncredito.Visible = false;
            this.btncredito.Click += new System.EventHandler(this.btncredito_Click);
            // 
            // lblcambio
            // 
            this.lblcambio.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcambio.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblcambio.Location = new System.Drawing.Point(157, 221);
            this.lblcambio.Name = "lblcambio";
            this.lblcambio.Size = new System.Drawing.Size(116, 25);
            this.lblcambio.TabIndex = 20;
            this.lblcambio.Text = "0.00";
            this.lblcambio.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblcambio.Visible = false;
            // 
            // lblnetoapagar
            // 
            this.lblnetoapagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnetoapagar.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblnetoapagar.Location = new System.Drawing.Point(185, 114);
            this.lblnetoapagar.Name = "lblnetoapagar";
            this.lblnetoapagar.Size = new System.Drawing.Size(100, 24);
            this.lblnetoapagar.TabIndex = 21;
            this.lblnetoapagar.Text = "0.00";
            this.lblnetoapagar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblsupago
            // 
            this.lblsupago.AutoSize = true;
            this.lblsupago.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsupago.Location = new System.Drawing.Point(31, 181);
            this.lblsupago.Name = "lblsupago";
            this.lblsupago.Size = new System.Drawing.Size(121, 25);
            this.lblsupago.TabIndex = 23;
            this.lblsupago.Text = "Su Pago $";
            // 
            // labelcambio
            // 
            this.labelcambio.AutoSize = true;
            this.labelcambio.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelcambio.Location = new System.Drawing.Point(31, 221);
            this.labelcambio.Name = "labelcambio";
            this.labelcambio.Size = new System.Drawing.Size(120, 25);
            this.labelcambio.TabIndex = 24;
            this.labelcambio.Text = "CAMBIO $";
            this.labelcambio.Visible = false;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(8, 114);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(170, 25);
            this.label18.TabIndex = 22;
            this.label18.Text = "Neto a Pagar $";
            // 
            // lbliva
            // 
            this.lbliva.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbliva.ForeColor = System.Drawing.Color.Goldenrod;
            this.lbliva.Location = new System.Drawing.Point(186, 90);
            this.lbliva.Name = "lbliva";
            this.lbliva.Size = new System.Drawing.Size(99, 24);
            this.lbliva.TabIndex = 25;
            this.lbliva.Text = "0.00";
            this.lbliva.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblsubtotal
            // 
            this.lblsubtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsubtotal.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblsubtotal.Location = new System.Drawing.Point(191, 63);
            this.lblsubtotal.Name = "lblsubtotal";
            this.lblsubtotal.Size = new System.Drawing.Size(94, 24);
            this.lblsubtotal.TabIndex = 17;
            this.lblsubtotal.Text = "0.00";
            this.lblsubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(115, 90);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(63, 25);
            this.label21.TabIndex = 18;
            this.label21.Text = "Iva $";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(59, 66);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(119, 25);
            this.label22.TabIndex = 19;
            this.label22.Text = "Subtotal $";
            // 
            // txtsupago
            // 
            this.txtsupago.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsupago.Location = new System.Drawing.Point(149, 179);
            this.txtsupago.Name = "txtsupago";
            this.txtsupago.Size = new System.Drawing.Size(124, 29);
            this.txtsupago.TabIndex = 16;
            this.txtsupago.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtsupago_KeyPress);
            // 
            // pbfachada
            // 
            this.pbfachada.Image = global::PuntoDeVenta.Properties.Resources.fachada;
            this.pbfachada.Location = new System.Drawing.Point(721, 11);
            this.pbfachada.Name = "pbfachada";
            this.pbfachada.Size = new System.Drawing.Size(291, 366);
            this.pbfachada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbfachada.TabIndex = 17;
            this.pbfachada.TabStop = false;
            // 
            // VentasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1027, 472);
            this.Controls.Add(this.pbfachada);
            this.Controls.Add(this.gbtotales);
            this.Controls.Add(this.txtcantidad);
            this.Controls.Add(this.txtpventa);
            this.Controls.Add(this.gbVenta);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtdescripcion);
            this.Controls.Add(this.gbCliente);
            this.Controls.Add(this.txtcodarticulo);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Name = "VentasForm";
            this.Text = "Punto de Venta - Ventas";
            this.Load += new System.EventHandler(this.VentasForm_Load);
            this.gbCliente.ResumeLayout(false);
            this.gbCliente.PerformLayout();
            this.gbVenta.ResumeLayout(false);
            this.gbVenta.PerformLayout();
            this.gbtotales.ResumeLayout(false);
            this.gbtotales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbfachada)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbCliente;
        private System.Windows.Forms.TextBox txttelefono;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.TextBox txtcodcliente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbVenta;
        private System.Windows.Forms.ListBox lbtotal;
        private System.Windows.Forms.ListBox lbprecio;
        private System.Windows.Forms.ListBox lbdescripcion;
        private System.Windows.Forms.ListBox lbcantidad;
        private System.Windows.Forms.ListBox lbcodigo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtcodarticulo;
        private System.Windows.Forms.TextBox txtdescripcion;
        private System.Windows.Forms.TextBox txtpventa;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblhora;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblfecha;
        private System.Windows.Forms.Label lblfolio;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtcantidad;
        private System.Windows.Forms.GroupBox gbtotales;
        private System.Windows.Forms.Label lblcambio;
        private System.Windows.Forms.Label lblnetoapagar;
        private System.Windows.Forms.Label lblsupago;
        private System.Windows.Forms.Label labelcambio;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label lbliva;
        private System.Windows.Forms.Label lblsubtotal;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtsupago;
        private System.Windows.Forms.Button btnnocredito;
        private System.Windows.Forms.Button btncredito;
        private System.Windows.Forms.PictureBox pbfachada;
    }
}