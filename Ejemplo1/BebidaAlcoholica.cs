using Calificaciones.Cafeteria;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace Ejemplo1
{
    internal class BebidaAlcoholica:Bebida
    {
        int GradosAlcohol;
        public int gradosAlcohol 
        {
            get {return GradosAlcohol; }
            set { GradosAlcohol = value; } 
        }
        public BebidaAlcoholica(string _nombre, string _tamaño, float _precio, int gradosAlcohol) : base(_nombre, _tamaño, _precio)
        {
            GradosAlcohol = gradosAlcohol;
        }
        public override string Preparar()
        {
            return "Preparando una : " + Nombre + " Alcoholica  de tamaño : " + Tamano;
        }
    }
}
