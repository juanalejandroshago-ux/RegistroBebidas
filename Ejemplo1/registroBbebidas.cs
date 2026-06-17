using Calificaciones.Cafeteria;
using Ejemplo1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace App3A.Cafeteria
{
    public partial class frmCafeteria : Form
    {
        private List<Bebida> bebidas;
        public frmCafeteria()
        {
            InitializeComponent();
            bebidas = new List<Bebida>();
        }

        private void rdbCaliente_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbCaliente.Checked)
            {
                lblExtra.Text = "Temperatura";
            }
        }

        private void rdbFrio_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbFrio.Checked)
            {
                lblExtra.Text = "Cantidad de hielos";
            }
        }

        private void rdbAlcohol_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbAlcohol.Checked)
            {
                lblExtra.Text = "Cantidad de alcohol";
            }
        }


        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //recatamos valores
            string nombre = txtNombre.Text.Trim();
            string tamano = cmbTamano.Text.Trim();
            float precio = float.Parse(txtPrecio.Text.Trim());
            int extra = int.Parse(txtExtra.Text.Trim());
            if (rdbCaliente.Checked)
            {
                bebidas.Add(new BebidaCaliente(nombre, tamano, precio, extra));
            }
            else if (rdbFrio.Checked)
            {
                bebidas.Add(new BebidaFria(nombre, tamano, precio, extra));
            }
            else if (rdbAlcohol.Checked)
            {
                bebidas.Add(new BebidaAlcoholica(nombre, tamano, precio, extra));
            }

            ActualizarListado();

            MessageBox.Show("Bebida agregada correctamente.");
            Limpiarcomponentes();
        }
        private void Limpiarcomponentes()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtExtra.Clear();
            cmbTamano.SelectedIndex = -1;
        }
       
        private void ActualizarListado()
        {
            txtListado.Clear();

            foreach (Bebida bebida in bebidas)
            {
                txtListado.AppendText(bebida.Nombre + Environment.NewLine);
            }

            lblContador.Text = bebidas.Count + " bebidas registradas";
        }
    }
}