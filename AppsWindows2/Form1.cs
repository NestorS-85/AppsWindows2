using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace AppsWindows2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtEdad.MaxLength = 2;
            txtApellido.MaxLength = 30;
            //comentario para ver cambios en GitHub

        }

        private void txtEdad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private bool ValidarCampo(System.Windows.Forms.TextBox campo)
        {
            if (string.IsNullOrWhiteSpace(campo.Text))
            {
                campo.BackColor = Color.IndianRed;
                return false;
            }

            campo.BackColor = Color.White;
            return true;
        }

        private void LimpiarColorCampo(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.TextBox campo)
            {
                campo.BackColor = Color.White;
            }
        }

        private void btAceptar_Click(object sender, EventArgs e)
        {
            bool apellidoOk = ValidarCampo(txtApellido);
            bool nombreOk = ValidarCampo(txtNombre);
            bool edadOk = ValidarCampo(txtEdad);
            bool direccionOk = ValidarCampo(txtDireccion);

            if (!apellidoOk || !nombreOk || !edadOk || !direccionOk)
            {
                if (!apellidoOk) txtApellido.Focus();
                else if (!nombreOk) txtNombre.Focus();
                else if (!edadOk) txtEdad.Focus();
                else if (!direccionOk) txtDireccion.Focus();

                MessageBox.Show("Completá los campos marcados en rojo.", "Atención");
                return;
            }

            string resumen = $"{txtApellido.Text.Trim()}, {txtNombre.Text.Trim()}, {txtEdad.Text.Trim()} años, {txtDireccion.Text.Trim()}";
            listResultado.Items.Add(resumen);

            txtApellido.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtEdad.Text = string.Empty;
            txtDireccion.Text = string.Empty;

            txtApellido.Focus();
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
