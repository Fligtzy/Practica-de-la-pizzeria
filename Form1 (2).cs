using System;
using System.Windows.Forms;

namespace PizzeriaLaToscana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Habilita los extras solo cuando hay un tamaño elegido
        private void rbTamano_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" || txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("El nombre y el teléfono no pueden estar vacíos.", "Validación");
                return;
            }
            if (!(rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked))
            {
                MessageBox.Show("Seleccione un tamaño de pizza.", "Validación");
                return;
            }
            if (!(rbLlevar.Checked || rbDomicilio.Checked || rbLocal.Checked))
            {
                MessageBox.Show("Seleccione un tipo de entrega.", "Validación");
                return;
            }

            decimal precio = 0;
            if (rbPersonal.Checked) precio = 250;
            else if (rbMediana.Checked) precio = 450;
            else precio = 700;

            if (chkQueso.Checked) precio += 80;
            if (chkPepperoni.Checked) precio += 100;
            if (chkVegetales.Checked) precio += 60;

            int cantidad = (int)nudCantidad.Value;
            decimal subtotal = precio * cantidad;
            decimal descuento = rbLlevar.Checked ? subtotal * 0.05m : 0;
            decimal recargo = rbDomicilio.Checked ? 150 : 0;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "TOTAL A PAGAR: RD$ " + total.ToString("N2");
            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;
            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;
            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;
            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir?", "Salir", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Close();
        }
    }
}
