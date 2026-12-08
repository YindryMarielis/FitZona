using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace FitZona
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Los servicios solo se habilitan cuando hay un plan elegido
        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            grpServicios.Enabled = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                Avisar("Escriba el nombre del cliente.", txtNombre);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                Avisar("Escriba el teléfono del cliente.", txtTelefono);
                return;
            }
            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                Avisar("Seleccione un plan.", rbBasico.Parent);
                return;
            }
            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                Avisar("Seleccione una forma de pago.", grpPago);
                return;
            }

            decimal subtotal = 0;
            if (rbBasico.Checked) subtotal = 1200;
            else if (rbEstandar.Checked) subtotal = 1800;
            else if (rbPremium.Checked) subtotal = 2500;

            if (chkEntrenador.Checked) subtotal += 1000;
            if (chkCasillero.Checked) subtotal += 300;
            if (chkSpinning.Checked) subtotal += 500;

            decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0;
            decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = Moneda(subtotal);
            lblDescuento.Text = Moneda(descuento);
            lblRecargo.Text = Moneda(recargo);
            lblTotal.Text = "TOTAL A PAGAR: " + Moneda(total);
            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 18;

            rbBasico.Checked = rbEstandar.Checked = rbPremium.Checked = false;
            chkEntrenador.Checked = chkCasillero.Checked = chkSpinning.Checked = false;
            rbEfectivo.Checked = rbTarjeta.Checked = rbTransferencia.Checked = false;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;
            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes) Close();
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            using (var fondo = new LinearGradientBrush(pnlEncabezado.ClientRectangle,
                Color.FromArgb(18, 52, 90), Color.FromArgb(30, 110, 138), LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(fondo, pnlEncabezado.ClientRectangle);
            }
        }

        private void Avisar(string mensaje, Control control)
        {
            pnlResumen.Visible = false;
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private static string Moneda(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", CultureInfo.InvariantCulture);
        }
    }
}
