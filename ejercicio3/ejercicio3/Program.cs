using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio3
{
    internal class Program
    {
        //se desea saber si un alumno aprueba o no el curso
        //se debe considerar las siguientes condiciones.
        //el alumno si: su promedio > 11
                    // y la nota proyecto>=12 o la nota de 
                    //examen >= 12
        static void Main(string[] args)
        {
            double prom, notProy, notExam;
            Console.WriteLine("ingrese el promedio: ");
            prom = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa nota de proyecto: ");
            notProy = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingresa nota de examen: ");
            notExam = double.Parse(Console.ReadLine());
            //validacion de notas
            if (prom<0 || prom>20 ||
                
        }
    }
}
