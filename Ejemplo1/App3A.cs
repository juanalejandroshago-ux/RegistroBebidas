using App3A.Cafeteria;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Ejemplo1
{
    public partial class App3A : Form
    {
        public App3A()
        {
            InitializeComponent();
        }

        private void cALCULADORAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCafeteria cafeteria_1 = new frmCafeteria();
            cafeteria_1.MdiParent = this;
            cafeteria_1.Show();
        }

        private void cAFETERIAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form cafeteria_1 = Application.OpenForms["frmCafeteria"];//indice descriptivo
            if (cafeteria_1 != null)
            {
                if(cafeteria_1.WindowState==FormWindowState.Minimized)
                    cafeteria_1.WindowState = FormWindowState.Normal;
                else 
                        cafeteria_1.Activate();
            }
            else 
            {
                cafeteria_1 = new frmCafeteria();
                cafeteria_1.MdiParent = this;
                cafeteria_1.Show();
            }
        }
    }
}
