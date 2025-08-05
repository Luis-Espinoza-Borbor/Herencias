using Herencias.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencias
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Empleado empleado = new Empleado(1, "0953469608", "Luis Alberto", "Espinoza Borbor", 20, "Mestizo", "Estudiante", 67);
            Console.WriteLine("Empleado");
            Console.WriteLine("id: " + empleado.Id);
            Console.WriteLine("cedula: " + empleado.Cedula);
            Console.WriteLine("Nombres: " + empleado.Nombres);
            Console.WriteLine("Apellidos: " + empleado.Apellidos);
            Console.WriteLine("Edad: " + empleado.Edad);
            Console.WriteLine("Color: " + empleado.Color);
            Console.WriteLine("Cargo: " + empleado.Cargo);
            Console.WriteLine("Salario: " + empleado.Salario);
            Console.ReadKey();

            Estudiante estudiante = new Estudiante(1, "0953469608", "Luis Alberto", "Espinoza Borbor", 20, "Mestizo", "Desarrollo de Software", 9);
            Console.WriteLine("Estudiante");
            Console.WriteLine("id: " + estudiante.Id);
            Console.WriteLine("cedula: " + estudiante.Cedula);
            Console.WriteLine("Nombres: " + estudiante.Nombres);
            Console.WriteLine("Apellidos: " + estudiante.Apellidos);
            Console.WriteLine("Edad: " + empleado.Edad);
            Console.WriteLine("Color: " + empleado.Color);
            Console.WriteLine("Carrera: " + estudiante.Carrera);
            Console.WriteLine("Promedio: " + estudiante.Promedio);
            Console.ReadKey();
        }
    }
}
