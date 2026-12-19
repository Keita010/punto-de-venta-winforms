using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using PuntoDeVenta.Data;
using PuntoDeVenta.Printing;
using PuntoDeVenta.Security;

namespace PuntoDeVenta.Forms
{
    public partial class VentasForm : Form
    {
        private sealed record LineaVenta(
            string Codigo,
            string Descripcion,
            decimal Cantidad,
            decimal Precio,
            decimal Importe);

        private readonly Cliente _cliente = new();
        private readonly Articulo _articulo = new();
        private readonly List<LineaVenta> _lineas = new();

        private int _clienteActual;
        private decimal _existenciaActual;
        private decimal _precioActual;
        private decimal _restoDeuda;
        private int _folio = 1;

        public VentasForm()
        {
            InitializeComponent();
            txtcodcliente.MaxLength = 10;
            txtcodarticulo.MaxLength = 20;
            txtcantidad.MaxLength = 8;
            txtsupago.MaxLength = 12;
        }

        private void VentasForm_Load(object sender, EventArgs e)
        {
            lblfecha.Text = DateTime.Now.ToShortDateString();
            lblhora.Text = DateTime.Now.ToShortTimeString();
            lblfolio.Text = _folio.ToString("0000", CultureInfo.InvariantCulture);
            ReiniciarVenta();
        }

        private void txtcodcliente_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
            if (e.KeyChar == (char)Keys.Escape)
            {
                Close();
                return;
            }
            if (e.KeyChar != (char)Keys.Enter || string.IsNullOrWhiteSpace(txtcodcliente.Text))
            {
                return;
            }
            if (!int.TryParse(txtcodcliente.Text.Trim(), out int codigo) || codigo < 0)
            {
                MostrarAviso("Código de cliente inválido.");
                return;
            }

            if (codigo == 0)
            {
                _clienteActual = 0;
                txtnombre.Text = "Público general";
                txttelefono.Clear();
                txtcodcliente.Enabled = false;
                txtcodarticulo.Enabled = true;
                txtcodarticulo.Focus();
                return;
            }

            try
            {
                DataTable datos = _cliente.Consulta(codigo);
                if (datos.Rows.Count == 0)
                {
                    MostrarAviso("Cliente inexistente.");
                    txtcodcliente.SelectAll();
                    txtcodcliente.Focus();
                    return;
                }
                _clienteActual = codigo;
                txtnombre.Text = datos.Rows[0]["nombre"].ToString();
                txttelefono.Text = datos.Rows[0]["telefono"].ToString();
                txtcodcliente.Enabled = false;
                txtcodarticulo.Enabled = true;
                txtcodarticulo.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el cliente.", ex);
            }
        }

        private void txtcodarticulo_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloNumeros(e);
            if (e.KeyChar == (char)Keys.Escape)
            {
                if (_lineas.Count > 0)
                {
                    MostrarTotales();
                }
                else
                {
                    CancelarCliente();
                }
                return;
            }
            if (e.KeyChar != (char)Keys.Enter || string.IsNullOrWhiteSpace(txtcodarticulo.Text))
            {
                return;
            }

            string codigo = txtcodarticulo.Text.Trim();
            try
            {
                DataTable datos = _articulo.Consulta(codigo);
                if (datos.Rows.Count == 0)
                {
                    MostrarAviso("Artículo inexistente.");
                    txtcodarticulo.Clear();
                    txtcodarticulo.Focus();
                    return;
                }

                DataRow fila = datos.Rows[0];
                txtdescripcion.Text = fila["descripcion"].ToString();
                _precioActual = Convert.ToDecimal(
                    fila["pventa"], CultureInfo.InvariantCulture);
                _existenciaActual = Convert.ToDecimal(
                    fila["existencia"], CultureInfo.InvariantCulture);
                txtpventa.Text = _precioActual.ToString("N2", CultureInfo.CurrentCulture);
                txtcantidad.Clear();
                txtcodarticulo.Enabled = false;
                txtcantidad.Enabled = true;
                txtcantidad.Focus();
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo consultar el artículo.", ex);
            }
        }

        private void txtcantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, txtcantidad);
            if (e.KeyChar == (char)Keys.Escape)
            {
                LimpiarArticuloActual();
                txtcodarticulo.Enabled = true;
                txtcodarticulo.Focus();
                return;
            }
            if (e.KeyChar != (char)Keys.Enter)
            {
                return;
            }
            if (!FormInput.TryParseDecimal(txtcantidad.Text, out decimal cantidad) || cantidad <= 0)
            {
                MostrarAviso("La cantidad debe ser mayor que cero.");
                txtcantidad.SelectAll();
                txtcantidad.Focus();
                return;
            }
            if (cantidad > _existenciaActual)
            {
                MostrarAviso(
                    "Existencia insuficiente. Disponible: " +
                    _existenciaActual.ToString("0.##", CultureInfo.CurrentCulture));
                txtcantidad.SelectAll();
                txtcantidad.Focus();
                return;
            }

            decimal importe = cantidad * _precioActual;
            string codigo = txtcodarticulo.Text.Trim();
            string descripcion = txtdescripcion.Text;
            _lineas.Add(new LineaVenta(codigo, descripcion, cantidad, _precioActual, importe));
            lbcodigo.Items.Add(codigo);
            lbcantidad.Items.Add(cantidad.ToString("0.##", CultureInfo.CurrentCulture));
            lbdescripcion.Items.Add(descripcion);
            lbprecio.Items.Add(_precioActual);
            lbtotal.Items.Add(importe);

            LimpiarArticuloActual();
            txtcodarticulo.Enabled = true;
            txtcodarticulo.Focus();
        }

        private void txtsupago_KeyPress(object sender, KeyPressEventArgs e)
        {
            FormInput.SoloDecimales(e, txtsupago);
            if (e.KeyChar == (char)Keys.Escape)
            {
                VolverAVenta();
                return;
            }
            if (e.KeyChar != (char)Keys.Enter)
            {
                return;
            }

            decimal total = CalcularTotal();
            if (!FormInput.TryParseDecimal(txtsupago.Text, out decimal pago) || pago < 0)
            {
                MostrarAviso("Escribe un pago válido.");
                txtsupago.SelectAll();
                txtsupago.Focus();
                return;
            }

            if (pago < total)
            {
                if (_clienteActual <= 0)
                {
                    MostrarAviso("El pago es insuficiente para un cliente de público general.");
                    txtsupago.Clear();
                    txtsupago.Focus();
                    return;
                }
                _restoDeuda = total - pago;
                btncredito.Text = "Cargar " +
                    _restoDeuda.ToString("C2", CultureInfo.CurrentCulture) +
                    " al cliente No. " + _clienteActual;
                btncredito.Visible = true;
                btnnocredito.Visible = true;
                return;
            }

            decimal cambio = pago - total;
            lblcambio.Text = cambio.ToString("N2", CultureInfo.CurrentCulture);
            lblcambio.Visible = true;
            labelcambio.Visible = true;
            btncredito.Visible = false;
            btnnocredito.Visible = false;
            _restoDeuda = 0m;

            try
            {
                ImprimirTicket("CONTADO");
            }
            catch (Exception ex)
            {
                Dialogs.Error(this, "No se pudo imprimir el ticket de la venta.", ex);
            }
            IncrementarFolio();
            ReiniciarVenta();
        }

        private void btnnocredito_Click(object sender, EventArgs e)
        {
            btncredito.Visible = false;
            btnnocredito.Visible = false;
            _restoDeuda = 0m;
            txtsupago.Clear();
            txtsupago.Focus();
        }

        private void btncredito_Click(object sender, EventArgs e)
        {
            if (_clienteActual <= 0 || _restoDeuda <= 0)
            {
                return;
            }

            btncredito.Enabled = false;
            btnnocredito.Enabled = false;
            try
            {
                DeudorService.RegistrarCargo(_clienteActual, _restoDeuda);
            }
            catch (Exception ex)
            {
                btncredito.Enabled = true;
                btnnocredito.Enabled = true;
                Dialogs.Error(this, "No se pudo registrar el crédito.", ex);
                return;
            }

            lblcambio.Text = "0.00";
            try
            {
                ImprimirTicket("CREDITO");
            }
            catch (Exception ex)
            {
                Dialogs.Error(
                    this,
                    "El crédito quedó registrado, pero el ticket no se pudo imprimir.",
                    ex);
            }
            IncrementarFolio();
            ReiniciarVenta();
        }

        private void MostrarTotales()
        {
            if (_lineas.Count == 0)
            {
                return;
            }

            decimal subtotal = CalcularSubtotal();
            decimal iva = 0m;
            decimal total = subtotal + iva;
            lblsubtotal.Text = subtotal.ToString("N2", CultureInfo.CurrentCulture);
            lbliva.Text = iva.ToString("N2", CultureInfo.CurrentCulture);
            lblnetoapagar.Text = total.ToString("N2", CultureInfo.CurrentCulture);
            lblsupago.Visible = true;
            txtsupago.Visible = true;
            txtsupago.Clear();
            lblcambio.Visible = false;
            labelcambio.Visible = false;
            btncredito.Visible = false;
            btnnocredito.Visible = false;
            txtcodarticulo.Enabled = false;
            txtcantidad.Enabled = false;
            pbfachada.Visible = false;
            gbtotales.Visible = true;
            txtsupago.Focus();
        }

        private void VolverAVenta()
        {
            gbtotales.Visible = false;
            pbfachada.Visible = true;
            txtsupago.Clear();
            btncredito.Visible = false;
            btnnocredito.Visible = false;
            _restoDeuda = 0m;
            txtcodarticulo.Enabled = true;
            txtcodarticulo.Focus();
        }

        private void CancelarCliente()
        {
            _clienteActual = 0;
            txtcodcliente.Enabled = true;
            txtcodcliente.Clear();
            txtnombre.Clear();
            txttelefono.Clear();
            txtcodarticulo.Enabled = false;
            txtcodarticulo.Clear();
            txtcodcliente.Focus();
        }

        private void LimpiarArticuloActual()
        {
            _precioActual = 0m;
            _existenciaActual = 0m;
            txtcodarticulo.Clear();
            txtdescripcion.Clear();
            txtpventa.Clear();
            txtcantidad.Clear();
            txtcantidad.Enabled = false;
        }

        private void ReiniciarVenta()
        {
            _lineas.Clear();
            _clienteActual = 0;
            _restoDeuda = 0m;
            lbcodigo.Items.Clear();
            lbcantidad.Items.Clear();
            lbdescripcion.Items.Clear();
            lbprecio.Items.Clear();
            lbtotal.Items.Clear();
            LimpiarArticuloActual();
            txtcodarticulo.Enabled = false;

            txtcodcliente.Enabled = true;
            txtcodcliente.Clear();
            txtnombre.Clear();
            txttelefono.Clear();
            txtnombre.Enabled = false;
            txttelefono.Enabled = false;

            gbtotales.Visible = false;
            pbfachada.Visible = true;
            lblcambio.Text = "0.00";
            lblcambio.Visible = false;
            labelcambio.Visible = false;
            btncredito.Visible = false;
            btnnocredito.Visible = false;
            btncredito.Enabled = true;
            btnnocredito.Enabled = true;
            lblsubtotal.Text = "0.00";
            lbliva.Text = "0.00";
            lblnetoapagar.Text = "0.00";
            txtsupago.Clear();

            lblfecha.Text = DateTime.Now.ToShortDateString();
            lblhora.Text = DateTime.Now.ToShortTimeString();
            ActiveControl = txtcodcliente;
        }

        private void IncrementarFolio()
        {
            _folio++;
            lblfolio.Text = _folio.ToString("0000", CultureInfo.InvariantCulture);
        }

        private decimal CalcularSubtotal()
        {
            decimal subtotal = 0m;
            foreach (LineaVenta linea in _lineas)
            {
                subtotal += linea.Importe;
            }
            return subtotal;
        }

        private decimal CalcularTotal()
        {
            return CalcularSubtotal();
        }

        private void ImprimirTicket(string tipoTicket)
        {
            string impresora = ResolverImpresora();
            if (!TicketPrinter.PrinterExists(impresora))
            {
                throw new InvalidOperationException(
                    "No se encontró la impresora \"" + impresora +
                    "\". Configura la variable POS_PRINTER con una impresora instalada.");
            }

            decimal subtotal = CalcularSubtotal();
            decimal iva = 0m;
            decimal total = subtotal + iva;
            decimal pago = FormInput.TryParseDecimal(txtsupago.Text, out decimal montoPago)
                ? montoPago
                : 0m;
            decimal cambio = FormInput.TryParseDecimal(lblcambio.Text, out decimal montoCambio)
                ? montoCambio
                : 0m;

            var ticket = new TicketPrinter();
            ticket.AddHeaderLine("Punto de Venta");
            ticket.AddHeaderLine("Sucursal Centro - Av. Ejemplo 123");
            ticket.AddHeaderLine("Tel: 555-0100");
            ticket.AddHeaderLine("");
            ticket.AddHeaderLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
            ticket.AddHeaderLine(
                "No. Ticket: " + lblfolio.Text + "  Atendió: " + AppSession.UsuarioActual);
            ticket.AddHeaderLine("Cliente: " +
                (txtnombre.Text.Length > 0 ? txtnombre.Text : "Público general"));
            ticket.AddHeaderLine("Venta: " + tipoTicket);

            foreach (LineaVenta linea in _lineas)
            {
                ticket.AddItem(
                    linea.Cantidad.ToString("0.##", CultureInfo.CurrentCulture),
                    linea.Descripcion + " #" + linea.Codigo,
                    linea.Importe.ToString("N2", CultureInfo.CurrentCulture));
            }

            ticket.AddTotal("Subtotal:$", subtotal.ToString("N2", CultureInfo.CurrentCulture));
            ticket.AddTotal("IVA:$", iva.ToString("N2", CultureInfo.CurrentCulture));
            ticket.AddTotal("Neto a Pagar:$", total.ToString("N2", CultureInfo.CurrentCulture));
            if (tipoTicket == "CREDITO")
            {
                ticket.AddTotal(
                    "Crédito:$", _restoDeuda.ToString("N2", CultureInfo.CurrentCulture));
            }
            ticket.AddTotal("Su pago:$", pago.ToString("N2", CultureInfo.CurrentCulture));
            ticket.AddTotal("Su cambio:$", cambio.ToString("N2", CultureInfo.CurrentCulture));
            ticket.AddFooterLine("¡Gracias por su compra!");
            ticket.AddFooterLine("Conserve este ticket");
            ticket.Print(impresora);
        }

        private static string ResolverImpresora()
        {
            string configurada = Environment.GetEnvironmentVariable("POS_PRINTER");
            if (!string.IsNullOrWhiteSpace(configurada))
            {
                return configurada.Trim();
            }
            string predeterminada = new PrinterSettings().PrinterName;
            if (string.IsNullOrWhiteSpace(predeterminada)
                || !TicketPrinter.PrinterExists(predeterminada))
            {
                throw new InvalidOperationException(
                    "No hay una impresora predeterminada. Configura la variable POS_PRINTER.");
            }
            return predeterminada;
        }

        private void MostrarAviso(string mensaje)
        {
            Dialogs.Warn(this, mensaje);
        }
    }
}
