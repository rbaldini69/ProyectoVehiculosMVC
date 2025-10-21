using ProyectoVehiculosMVC.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoVehiculosMVC.Models;

namespace ProyectoVehiculosMVC.Controller
{
    internal class VehiculoController
    {
        private readonly VehiculoRepository _vehiculoRepository= new VehiculoRepository();

        public void TraerTodos()
        {
            var vehiculos = _vehiculoRepository.TraerTodos();
            foreach (var vehiculo in vehiculos)
            {
                Console.WriteLine(vehiculo.MostrarInfo());
            }
        }
        public void AgregarVehiculo(Vehiculo vehiculo)
        {
            _vehiculoRepository.AgregarVehiculo(vehiculo);
        }
        public void EliminarVehiculo(int id)
        {
            bool eliminado = _vehiculoRepository.EliminarVehiculo(id);
            if (eliminado)
            {
                Console.WriteLine($"Vehículo con ID {id} eliminado correctamente.");
            }
            else
            {
                Console.WriteLine($"Vehículo con ID {id} no encontrado.");
            }
        }
        public void ActualizarVehiculo(Vehiculo vehiculo)
        {
            bool actualizado = _vehiculoRepository.ActualizarVehiculo(vehiculo);
            if (actualizado)
            {
                Console.WriteLine($"Vehículo con ID {vehiculo.GetId()} actualizado correctamente.");
            }
            else
            {
                Console.WriteLine($"Vehículo con ID {vehiculo.GetId()} no encontrado.");
            }
        }

    }
}
