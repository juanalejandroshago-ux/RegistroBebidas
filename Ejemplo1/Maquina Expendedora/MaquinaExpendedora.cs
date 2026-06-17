using Ejemplo1.Maquina_Expendedora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Ejemplo1
{
    public partial class MaquinaExpendedora : Form
    {
        private List<Producto> productos;
        private float totalVentas = 0;
        public MaquinaExpendedora()
        {
            InitializeComponent();
            productos = new List<Producto>();

            productos.Add(new Producto("Sabritas", 18, 10));
            productos.Add(new Producto("Coca Cola", 20, 15));

            foreach (Producto p in productos)
            {
                cmbProductos.Items.Add(p.Nombre);
            }

            cmbProductos.SelectedIndex = 0;
        }
        private void MaquinaExpendedora_Load(object sender, EventArgs e)
        {

        }

        private void cmbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {

            Producto p = productos[cmbProductos.SelectedIndex];

            lblNombre.Text = "Nombre: " + p.Nombre;
            lblPrecio.Text = "Precio: $" + p.Precio;
            lblStock.Text = "Stock: " + p.Stock;
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {

            Producto p = productos[cmbProductos.SelectedIndex];

            int cantidad = (int)nudCantidad.Value;

            if (p.Comprar(cantidad))
            {
                float total = p.Precio * cantidad;
                totalVentas += total;
                txtHistorial.AppendText(
    p.Nombre + " x" + cantidad +
    " = $" + total +
    Environment.NewLine);
                lblStock.Text = "Stock: " + p.Stock;
                lblTotal.Text = "Total vendido: $" + totalVentas;
                MessageBox.Show("Compra realizada");
            }
        }
    }

}
