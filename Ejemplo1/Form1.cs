using Calificaciones.Cafeteria;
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
            ActualizarEtiqueta();
        }

        private void rdbFria_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEtiqueta();
        }

        private void rdbAlcohol_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEtiqueta();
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
            else
            {
                bebidas.Add(new BebidaFria(nombre, tamano, precio, extra));
            }

            MessageBox.Show("Bebida agregada Correctamente tienes " + bebidas.Count + " Bebidas registradas");
            Limpiarcomponentes();
        }

        private void Limpiarcomponentes()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtExtra.Clear();
            cmbTamano.SelectedIndex = -1;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void ActualizarEtiqueta()
        {
            lblExtra.Text = "";
            if (rdbCaliente.Checked)
            {
                lblExtra.Text = "Temperatura";
            }
            else if (rdbFrio.Checked)
            {
                lblExtra.Text = "Cantidad de hielos";
            }
            else if (rdbAlcohol.Checked)
            {
                lblExtra.Text = "Cantidad de alcohol";
            }
        }

        private void cmbTamano_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}