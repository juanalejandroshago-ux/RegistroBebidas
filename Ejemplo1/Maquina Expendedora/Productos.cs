using System;
using System.Collections.Generic;
using System.Text;

namespace Ejemplo1.Maquina_Expendedora
{
    public class Producto
    {
        public string Nombre { get; set; }
        public float Precio { get; set; }
        public int Stock { get; set; }

        public Producto(string nombre, float precio, int stock)
        {
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }

        public bool Comprar(int cantidad)
        {
            if (cantidad <= Stock)
            {
                Stock -= cantidad;
                return true;
            }

            return false;
        }
    }
}
