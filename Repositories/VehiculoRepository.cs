using ProyectoVehiculosMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoVehiculosMVC.Repositories
{
    internal class VehiculoRepository
    {
        private static List<Models.Vehiculo> vehiculos = new List<Models.Vehiculo>()
        {
            new Auto(1, "Auto Deportivo", "Ferrari", "488 GTB", 2020, 2),
            new Moto(2, "Moto Naked", "Yamaha", "MT-07", 2019, 689)
        };

        public List<Vehiculo> TraerTodos()
        {
            return vehiculos;
        }
        public Vehiculo TraerPorId(int id)
        {
            foreach (var vehiculo in vehiculos)
            {
                if (vehiculo.GetId() == id)
                {
                    return vehiculo;
                }
            }
            return null;

        }
        public void AgregarVehiculo(Vehiculo vehiculo)
        {
            vehiculos.Add(vehiculo);
        }

        public bool EliminarVehiculo(int id)
        {
            var vehiculoAEliminar = TraerPorId(id);
            if (vehiculoAEliminar != null)
            {
                vehiculos.Remove(vehiculoAEliminar);
                return true;
            }
            return false;
        }
        public bool ActualizarVehiculo(Vehiculo vehiculoActualizado)
        {
            for (int i = 0; i < vehiculos.Count; i++)
            {
                if (vehiculos[i].GetId() == vehiculoActualizado.GetId())
                {
                    vehiculos[i] = vehiculoActualizado;
                    return true;
                }
            }
            return false;
        }

        

    }
}
