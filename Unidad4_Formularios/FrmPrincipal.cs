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
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            foreach (Control ctl in this.Controls)
            {
                if (ctl is MdiClient)
                {
                  
                    ctl.BackColor = Color.MistyRose;
                }
            }
        }

        private void registroToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void conversorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmConversor ventanaConv = new FrmConversor();
            ventanaConv.MdiParent = this;
            ventanaConv.Show();

        }

        private void fibonacciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmFibonacci ventanaFib = new FrmFibonacci();
            ventanaFib.MdiParent = this;
            ventanaFib.Show();
        }

        private void registroToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmRegistro hijo = new FrmRegistro();
            hijo.MdiParent = this;
            hijo.Show();
        }

        private void fibonacciToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmFibonacci ventanaFib = new FrmFibonacci();
            ventanaFib.MdiParent = this;
            ventanaFib.Show();
        }

        private void a(object sender, EventArgs e)
        {

        }
    }

}
