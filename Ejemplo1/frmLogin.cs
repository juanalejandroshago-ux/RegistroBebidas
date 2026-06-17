using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Ejemplo1
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario=textBox1.Text.Trim();
            string contra=textBox2.Text.Trim();
            if (usuario=="luis" && contra=="mendoza")
            {

            }
        }
    }
}
