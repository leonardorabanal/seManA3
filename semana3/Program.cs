using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Que lea e imprima los nombres , edad y estatura 
            //de un alumno y determinar su año de nacimiento

            //entrada (declarar variable)
            string nombres; // a-z 1-9 $"!$#!
            int edad;              // 18
            float estatura;       // 1.80
            int anio;

            //proceso(logica)
            Console.WriteLine("ingrese su nombre: ");
           nombres =  Console.ReadLine();//leer lineas en la consola

            Console.WriteLine("ingrese su edad: ");
            edad =int.Parse( Console.ReadLine());//leer lineas en la consola
            Console.WriteLine("ingrese su estatura: ");
            estatura =float.Parse (Console.ReadLine());//leer lineas en la consola
            anio = 2025 - edad; // anio = 2025 - 30 

            //salida(imprimir resultados)
            Console.WriteLine("bienvenido!!!!");
            Console.WriteLine(nombres + "tu edad es:" + edad + "años");
            Console.WriteLine("y tu año de nacimiento es" + anio);

        }
    }
}
