using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calificaciones.Cafeteria
{
    internal class Bebida
    {
        //atributos 
        protected string nombre;
        protected string tamano;
        protected float precio;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Tamano
        {
            get { return tamano; }
            set { tamano = value; }
        }

        public float Precio
        {
            get { return precio; }
            set
            {
                if (value > 0)
                    precio = value;
            }
        }

        //constructor parametrizado
        public Bebida(string _nombre, string _tamaño, float _precio)
        {
            Nombre = _nombre;
            Tamano = _tamaño;
            Precio = _precio;
        }

        // contructor vacio
        public Bebida()
        {
            Nombre = "";
            Tamano = "";
            Precio = 0.0F;
        }

        //metodos 
        public virtual string Preparar()
        {
            return "Preparando un : " + Nombre + " de tamaño : " + Tamano;
        }

        public void Descuento(float descuento)
        {
            Precio = Precio * (1 - (descuento / 100));
        }

    }
}