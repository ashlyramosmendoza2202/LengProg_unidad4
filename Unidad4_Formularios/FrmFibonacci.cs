using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Unidad4_Formularios
{
    public partial class FrmFibonacci : Form
    {
        public FrmFibonacci()
        {
            InitializeComponent();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
                     ListaNumeros.Items.Clear();

            {   int limite;
              
                    if (int.TryParse(textBox1.Text, out limite))
                    {
                        int a = 0;
                        int b = 1;

                        ListaNumeros.Items.Add(a);

                      
                        for (int i = 0; i < limite - 1; i++)
                        {
                            ListaNumeros.Items.Add(b);
                            int auxiliar = a + b;
                            a = b;
                            b = auxiliar;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Por favor, escribe un número en el cuadrito.");
                    }
                }
            }
        

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
           
        {
        
            ListaNumeros.Items.Clear();

        
            textBox1.Clear();

          
            textBox1.Focus();
        }
    }
    }
}