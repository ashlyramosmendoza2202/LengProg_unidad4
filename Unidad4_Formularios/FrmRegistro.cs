using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Unidad4_Formularios
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingresa al menos el nombre.");
                return;
            }


            dgvDatos.Rows.Add(
                txtNombre.Text,
                txtApellido.Text,
                txtCedula.Text,
                txtTelefono.Text,
                txtCorreo.Text,
                txtDireccion.Text,
                txtEdad.Text,
                txtCiudad.Text,
                txtOcupacion.Text,
                txtEstadoCivil.Text,
                txtNacionalidad.Text,
                txtFechaNac.Text
            );


            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtEdad.Clear();
            txtCiudad.Clear();
            txtOcupacion.Clear();
            txtNacionalidad.Clear();
            txtFechaNac.Clear();

            txtNombre.Focus();
        }

        private void txtEstadoCivil_SelectedIndexChanged(object sender, EventArgs e)
        {

            {
                string estadoElegido = txtEstadoCivil.SelectedItem.ToString();

            }
        }



        private void btnLimpiar_Click(object sender, EventArgs e)
        {

            {
                dgvDatos.Rows.Clear();
            }
        }
    }
}
