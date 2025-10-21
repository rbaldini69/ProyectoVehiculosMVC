using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoVehiculosMVC.Models
{
    internal class Moto:Vehiculo
    {
        private int cilindrada;
        public int GetCilindrada()
        {
            return cilindrada;
        }
        public void SetCilindrada(int cilindrada)
        {
            this.cilindrada = cilindrada;
        }
        public Moto(int id, string nombre, string marca, string modelo, int anio, int cilindrada)
            : base(id, nombre, marca, modelo, anio)
        {
            this.cilindrada = cilindrada;
        }
        public override string MostrarInfo()
        {
            return $"{base.MostrarInfo()}, Cilindrada: {cilindrada}cc";
        }

    }
}
