using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    internal class Program
    {
        //crear un programa que permita ingresar una
        //contraseña y valide la condicion:
        //- La contraseña debe de estar incluida la
        //palabra "java"
        //si no cumple la condicion el programa termina
        //cotra "java1452" ok -> "java12" (x)
        //contra "452java" ok
        static void Main(string[] args)
        {
            string contra;

            Console.WriteLine("Ingrese la contraseña: ");
            contra = Console.ReadLine();//4521sdad

            //Validación de la contraseña
            //Length(): cantidad de caracteres
            //contains():verificar si contien palabra
            if (contra.Length >= 8 && contra.Contains("java"))
            {
                Console.WriteLine("Contraseña válida");
            }
            else
            
                Console.WriteLine("Contraseña inválida");
            
        }
    }
}
