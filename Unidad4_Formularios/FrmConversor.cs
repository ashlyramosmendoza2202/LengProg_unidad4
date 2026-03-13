using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Unidad4_Formularios
{
    public partial class FrmConversor : Form
    {
        public FrmConversor()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            try
            {
                double monto = Convert.ToDouble(txtMonto.Text);
                double tasa = 60.50;
                double resultado = 0;

         
                if (cmbOrigen.SelectedIndex == 0)
                {
                 
                    resultado = monto / tasa;
                    lblResultado.Text = "Resultado: " + resultado.ToString("N2") + " USD";
                }
                else
                {
              
                    resultado = monto * tasa;
                    lblResultado.Text = "Resultado: " + resultado.ToString("N2") + " DOP";
                }
            }
            catch
            {
                lblResultado.Text = "Escribe un número válido";
            }
        }
    }
}



