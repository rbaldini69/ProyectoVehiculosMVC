using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoVehiculosMVC.Models
{
    internal abstract class Vehiculo
    {
        private int id;
        private string nombre;
        private string marca;
        private string modelo;
        private int anio;

        public int GetId()
        {
            return id;
        }

        public void SetId(int id)
        {
            this.id = id;
        }

        public string GetNombre()
        {
            return nombre;
        }

        public void SetNombre(string nombre)
        {
            this.nombre = nombre;
        }

        public string GetMarca()
        {
            return marca;
        }

        public void SetMarca(string marca)
        {
            this.marca = marca;
        }

        public string GetModelo()
        {
            return modelo;
        }

        public void SetModelo(string modelo)
        {
            this.modelo = modelo;
        }

        public int GetAnio()
        {
            return anio;
        }

        public void SetAnio(int anio)
        {
            this.anio = anio;
        }

        public Vehiculo(int id, string nombre, string marca, string modelo, int anio)
        {
            this.id = id;
            this.nombre = nombre;
            this.marca = marca;
            this.modelo = modelo;
            this.anio = anio;
        }
        // Provide a default implementation for MostrarInfo to avoid CS0205
        public virtual string MostrarInfo()
        {
            return $"ID: {id}, Nombre: {nombre}, Marca: {marca}, Modelo: {modelo}, Año: {anio}";
        }

        public override string ToString()
        {
            return MostrarInfo();
        }
    }
}
