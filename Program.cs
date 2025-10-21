using ProyectoVehiculosMVC.Controller;
using System;
using ProyectoVehiculosMVC.Models;
namespace ProyectoVehiculosMVC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            VehiculoController vehiculoController = new VehiculoController();

            vehiculoController.TraerTodos();

            // Aquí puedes agregar más interacciones con el controlador si lo deseas

            vehiculoController.AgregarVehiculo(new Models.Auto(3, "Auto Familiar", "Toyota", "Camry", 2021, 4));

            vehiculoController.ActualizarVehiculo(new Models.Moto(2, "Moto Deportiva", "Yamaha", "R1", 2020, 998));

            vehiculoController.TraerTodos();
        }
    }
}
