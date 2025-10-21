using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoVehiculosMVC.Models
{
    internal class Auto : Vehiculo
    {
        private int cantidadPuertas;

        public int GetCantidadPuertas()
        {
            return cantidadPuertas;
        }
        public void SetCantidadPuertas(int cantidadPuertas)
        {
            this.cantidadPuertas = cantidadPuertas;
        }
        public Auto(int id, string nombre, string marca, string modelo, int anio, int cantidadPuertas)
            : base(id, nombre, marca, modelo, anio)
        {
            this.cantidadPuertas = cantidadPuertas;
        }
       


        public override string MostrarInfo()
        {
            return $"{base.MostrarInfo()}, Cantidad de Puertas: {cantidadPuertas}";
        }
    }
}
